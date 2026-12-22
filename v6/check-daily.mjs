import {readFileSync} from 'node:fs'
import assert from 'node:assert/strict'
const src=readFileSync('test65.mjs','utf8')
const deadline=src.match(/const stop=.*$/m)[0]
const loop=src.match(/while\(ws.readyState.*\{/)[0]
const check=Function('daily','Date','ws','WebSocket','alive',deadline+';return ()=>{'+loop+'return true}return false}')
let t=0
const ws={readyState:1},inputs=[{now:()=>t},ws,{OPEN:1},()=>true]
const daily=check(true,...inputs),test=check(false,...inputs)
assert(daily()&&test())
t=180001
assert(daily()&&!test())
t=86400000
assert(daily())
ws.readyState=3
assert(!daily())
assert(src.includes('const timeout=daily?null:'))
assert(!/Request-Exit|SendKeys|Stop-Process|\.Kill\(/.test(readFileSync('StarCourt.ps1','utf8')))
console.log('PASS simulated deadlines and disconnection')
