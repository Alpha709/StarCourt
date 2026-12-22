import {defaults,theme} from './settings65.mjs'
import {mountCourt} from './inline.mjs'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
const css=theme(defaults)
for(const paused of [true,false]){
 const opts=defaults.split(',');opts[4]=String(paused)
 const src=theme(opts.join(','))
 const dial=[...src.matchAll(/svg\+xml;base64,([^"]+)/g)].map(m=>Buffer.from(m[1],'base64').toString()).find(x=>x.includes('-240 -240'))
 assert.equal((dial.match(/<animateMotion/g)||[]).length,paused?0:4)
 assert.equal((dial.match(/stroke-dasharray="2 5"/g)||[]).length,4)
}
writeFileSync('StarCourt-Preview.html',`<!doctype html><html class="dark"><meta charset=utf-8><title>星庭 · 天体与昼夜预览</title><style>body{margin:0}main{height:100vh}${css}</style><body><main class="group/thread-scroll-layout" data-request-input-activity-root></main><script>
const mount=${mountCourt.toString()}
const ui=mount('main','${defaults}')
setInterval(()=>{if(ui.poll().toggle)document.documentElement.classList.toggle('dark')},100)
</script></body></html>`)
console.log('4 moving + paused orbits OK')
