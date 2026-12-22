import {mountCourt} from './inline.mjs'
import {writeFileSync} from 'node:fs'
import {theme,footerSelector,defaults} from './settings65.mjs'
import {readFileSync} from 'node:fs'
import {setTimeout as wait} from 'node:timers/promises'
import assert from 'node:assert/strict'
import {createHash} from 'node:crypto'
const port=Number(process.argv[2])
assert(Number.isInteger(port)&&port>=1024&&port<=65535)
const host='127.0.0.1:'+port
const css=readFileSync(new URL('embedded.css',import.meta.url),'utf8')
assert.equal(createHash('sha256').update(css).digest('hex'),'3be5ca0e91d7f4154aea34e7ba557dbc68f6dd71707d6c7f0d8e084cc8ea9f53')
const selector=css.split('{')[0].trim()
const daily=process.argv[4]==='daily'
const timeout=daily?null:setTimeout(()=>{console.log('Test timeout');process.exit(2)},375000)
const observed=new Set()
let stage='starting', applied=false
function alive(){if(process.argv[3]==="0")return true;try{process.kill(Number(process.argv[3]),0);return true}catch{return false}}
async function inspect(page){
 const url=new URL(page.webSocketDebuggerUrl)
 assert(url.host===host&&url.protocol==='ws:'&&url.pathname.startsWith('/devtools/page/'))
 const ws=new WebSocket(url)
 let id=0
 try{
  stage='connect'
  await new Promise((ok,no)=>{
   ws.onopen=ok
   ws.onerror=()=>no(Error('page unavailable'))
   AbortSignal.timeout(2500).onabort=()=>no(Error('connect timeout'))
  })
  function send(method,params={}){
   stage=method
   const seq=++id
   return new Promise((ok,no)=>{
    const timer=setTimeout(()=>no(Error('response timeout')),5000)
    ws.onmessage=e=>{
     const msg=JSON.parse(e.data)
     if(msg.id!==seq)return
     clearTimeout(timer)
     if(msg.error)no(Error('protocol error '+msg.error.code))
     else ok(msg.result)
    }
    ws.send(JSON.stringify({id:seq,method,params}))
   })
  }
  const lookup=async()=>{
   const {root}=await send('DOM.getDocument',{depth:0})
   return (await send('DOM.querySelector',{nodeId:root.nodeId,selector})).nodeId
  }
  await send('DOM.enable')
  const nodeId=await lookup()
  if(!nodeId){
   const {root}=await send('DOM.getDocument',{depth:0})
   for(const key of ['[data-request-input-activity-root]','[class~="group/thread-scroll-layout"]','.thread-scroll-container','[class~="[container-name:home-main-content]"]']){
    const hit=await send('DOM.querySelector',{nodeId:root.nodeId,selector:key})
    if(hit.nodeId&&!observed.has(key)){observed.add(key);console.log('Layout marker available:',key)}
   }
  }
  if(!nodeId)return false
  const box=(await send('DOM.getBoxModel',{nodeId})).model
  if(box.width<100||box.height<100)return false
  console.log('Matched chat/home',box.width,box.height)
  await send('CSS.enable')
  const frameId=(await send('Page.getFrameTree')).frameTree.frame.id
  const {styleSheetId}=await send('CSS.createStyleSheet',{frameId})
  const paint=text=>send('CSS.setStyleSheetText',{styleSheetId,text})
  async function layers(el){
   const {computedStyle}=await send('CSS.getComputedStyleForNode',{nodeId:el})
   const bg=computedStyle.find(x=>x.name==='background-image')?.value||''
   return bg.includes('data:image/webp')&&bg.includes('data:image/png')&&bg.split('data:image/svg+xml').length>=3&&bg.includes('radial-gradient')
  }
  let court
  applied=true
  try{
   await paint(theme(defaults))
   await wait(500)
   if(!await layers(nodeId))throw Error('Expected layers missing')
   const prefs=new URL('controls/preferences.txt',import.meta.url)
   let previous=''
   if(process.argv[3]==='0'){
    let initial=defaults
    try{const saved=readFileSync(prefs,'utf8').trim();theme(saved);initial=saved}catch{}
    const {executionContextId}=await send('Page.createIsolatedWorld',{frameId,worldName:'StarCourtUI'})
    const mount=await send('Runtime.evaluate',{contextId:executionContextId,expression:'('+mountCourt.toString()+')('+JSON.stringify(selector)+','+JSON.stringify(initial)+')'})
    if(!mount.result.objectId||mount.exceptionDetails)throw Error('Inline UI unavailable')
    court=mount.result.objectId
    console.log('Inline StarCourt mounted')
   }
   const stop=daily?Infinity:Date.now()+180000
   console.log(daily?'StarCourt active until Codex exits':process.argv[3]==='0'?'Inline controls active for 180s.':'Controls active for 180s.')
   while(ws.readyState===WebSocket.OPEN&&alive()&&Date.now()<stop){
    await wait(500)
    let changePending=false
    if(court){
     const status=await send('Runtime.callFunctionOn',{objectId:court,functionDeclaration:'function(){return this.poll()}',returnByValue:true})
     const change=status.result.value
     if(change?.toggle===true)console.log('STARCOURT_TOGGLE_NATIVE')
     if(change?.settings){changePending=true;theme(change.settings);writeFileSync(prefs,change.settings)}
    }
    if(court&&previous&&!changePending)continue
    let raw
    try{raw=readFileSync(prefs,'utf8').replace(/^\uFEFF/,'').trim()}catch{raw=defaults}
    if(raw===previous)continue
    let next
    try{next=theme(raw)}catch{continue}
    await paint(next)
    if(next){
     try{
      const {root}=await send('DOM.getDocument',{depth:0})
      const {nodeIds}=await send('DOM.querySelectorAll',{nodeId:root.nodeId,selector:footerSelector})
      let hidden=0
      for(const el of nodeIds){
       const {computedStyle}=await send('CSS.getComputedStyleForNode',{nodeId:el})
       if(computedStyle.some(x=>x.name==='opacity'&&x.value==='0'))hidden++
      }
      console.log('Footer layers hidden:',hidden,'of',nodeIds.length)
      if(!nodeIds.length){
       for(const selector of ['.background-uNUrfY','[data-thread-scroll-footer]','[data-thread-footer-background]','.thread-composer-column','.thread-scroll-container']){
        const hit=await send('DOM.querySelector',{nodeId:root.nodeId,selector})
        console.log(selector,Boolean(hit.nodeId))
       }
      }
     }catch{console.log('Footer check unavailable')}
    }
    previous=raw
    console.log('Settings applied')
   }
  }finally{
   if(ws.readyState===WebSocket.OPEN&&court)await send('Runtime.callFunctionOn',{objectId:court,functionDeclaration:'function(){this.remove()}'}).catch(()=>{})
   if(ws.readyState===WebSocket.OPEN)await paint('')
   console.log('Test stylesheet cleared')
  }
  if(ws.readyState!==WebSocket.OPEN)return true
  const end=await lookup()
  if(end&&await layers(end))throw Error('layers still present')
  return true
 }finally{ws.close()}
}
async function main(){
 const end=Date.now()+150000
 for(let i=0;Date.now()<end;i++){
  if(!alive())return
  stage='list local windows'
  const pages=await (await fetch('http://'+host+'/json/list',{redirect:'error',signal:AbortSignal.timeout(3000)})).json()
  const local=pages.filter(p=>p.type==='page'&&/^(app|codex):/.test(p.url))
  if(i%5===0)console.log("Waiting for chat/home. Remaining seconds:",Math.ceil((end-Date.now())/1000),"Local pages:",local.length)
  for(const page of local){
   try{if(await inspect(page))return}
   catch(e){if(applied)throw e;console.log('Retry',stage,e.message)}
  }
  await wait(2000)
 }
 throw Error('No visible chat/home matched within 150s. No CSS applied.')
}
try{await main()}catch(e){console.log('FAILED',stage,e.message);process.exitCode=1}
finally{clearTimeout(timeout)}



