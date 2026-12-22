setTimeout(()=>process.exit(2),32000).unref()
import {readFileSync} from 'node:fs'
import {join,basename} from 'node:path'
import {tmpdir} from 'node:os'
import assert from 'node:assert/strict'
const dir=process.argv[2]
assert(/^StarCourt-[0-9a-f-]{36}$/.test(basename(dir))&&join(tmpdir(),basename(dir))===dir)
const port=Number(readFileSync(join(dir,'DevToolsActivePort'),'utf8').split('\n')[0])
const host='127.0.0.1:'+port
let pages,page;for(let attempt=0;attempt<22;attempt++){pages=await (await fetch('http://'+host+'/json/list',{redirect:'error'})).json()
page=pages.find(p=>p.type==='page'&&/^(app|codex|file):/.test(p.url))
if(page)break;await new Promise(ok=>setTimeout(ok,1000))}if(!page){console.log('No local app page',pages.map(p=>[p.type,p.url.split(':')[0]]));process.exit(1)}
const url=new URL(page.webSocketDebuggerUrl)
assert(url.host===host&&url.protocol==='ws:')
await new Promise(ok=>setTimeout(ok,4500))
const ws=new WebSocket(url)
await new Promise((ok,no)=>{ws.onopen=ok;ws.onerror=no})
let id=0
function send(method,params={}){
 const seq=++id
 return new Promise((ok,no)=>{
  ws.onmessage=e=>{const msg=JSON.parse(e.data);if(msg.id===seq)msg.error?no(Error(method+msg.error.code)):ok(msg.result)}
  ws.send(JSON.stringify({id:seq,method,params}))
 })
}
try{
 await send('DOM.enable')
 await send('CSS.enable')
 const {root}=await send('DOM.getDocument',{depth:0})
 const query=async selector=>(await send('DOM.querySelector',{nodeId:root.nodeId,selector})).nodeId
 const css=readFileSync(new URL('embedded.css',import.meta.url),'utf8').trim()
 const hostNode=await query(css.split('{')[0])
 const nodeId=hostNode||await query('body')
 assert(nodeId)
 const frameId=(await send('Page.getFrameTree')).frameTree.frame.id
 const {styleSheetId}=await send('CSS.createStyleSheet',{frameId})
 const paint=text=>send('CSS.setStyleSheetText',{styleSheetId,text})
 const bg=async(name="background-image")=>(await send('CSS.getComputedStyleForNode',{nodeId})).computedStyle.find(x=>x.name===name).value
 const before=await bg(),color=await bg("background-color")
 try{
  await paint(hostNode?css:css.replaceAll(css.split('{')[0],'body'))
  const after=await bg()
  console.log(hostNode?'chat/home':'temporary body only','stars:',after.includes('data:image/svg+xml'),'gradient:',after.includes('radial-gradient'))
   const png=after.split('data:image/png').length-1
  const svg=after.split('data:image/svg+xml').length-1
  console.log({png,svg})
  assert(png===2&&svg===2&&after.includes('radial-gradient'))
 }finally{
  await paint(''); await new Promise(ok=>setTimeout(ok,600))
  assert.equal(before===await bg(),true)
  assert.equal(await bg('background-color'),color); console.log('restored: true')
 }
}finally{ws.close()}
 





