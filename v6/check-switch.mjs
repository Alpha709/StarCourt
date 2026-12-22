import {mountCourt} from './inline.mjs'
import {writeFileSync} from 'node:fs'
import {defaults} from './settings65.mjs'
writeFileSync('controls/switch-check.html',`<!doctype html><body><main style="height:600px"></main><script>
const mount=${mountCourt.toString().replace('if(e.isTrusted)switchMode()','switchMode()').replace("mode:'closed'","mode:'open'")}
let calls=0,reveal=false,fade=false
const ui=mount('main','${defaults}')
const btn=document.querySelector('#starcourt-inline').shadowRoot.querySelector('button')
const tick=setInterval(()=>{
 for(const a of document.getAnimations()){
  if(a.effect.getKeyframes().some(k=>k.clipPath))reveal=true
  if(a.effect.target.tagName==='DIV'&&a.effect.getKeyframes().some(k=>k.opacity))fade=true
 }
 if(ui.poll().toggle){calls++;if(calls!==2)document.documentElement.classList.toggle('dark')}
},25)
btn.click();btn.click()
setTimeout(()=>btn.click(),1800)
setTimeout(()=>btn.click(),7700)
setTimeout(()=>{
 clearInterval(tick);ui.remove()
 document.body.dataset.details=[calls,reveal,fade].join('-')
 document.body.dataset.test=calls===3&&reveal&&fade&&!document.querySelector('div[aria-hidden]')&&!document.documentElement.classList.contains('dark')?'PASS':'FAIL'
},9600)
</script>`)
