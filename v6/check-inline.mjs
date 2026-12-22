import {mountCourt} from './inline.mjs'
import {theme,defaults} from './settings65.mjs'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
const svg=Buffer.from(theme(defaults).match(/svg\+xml;base64,([^"]+)/)[1],'base64').toString()
console.log('Twinkling stars:',svg.split('<animate ').length-1)
assert(svg.includes('starMist')&&svg.includes('<animate '))
writeFileSync('controls/inline-check.html',`<!doctype html><meta charset=utf-8><main style="height:600px"></main><script>
const mount=${mountCourt.toString().replace("mode:'closed'","mode:'open'")}
const ui=mount('main','${defaults}')
const host=document.querySelector('#starcourt-inline'),root=host.shadowRoot
const btn=root.querySelector('button'),panel=root.querySelector('section')
btn.dispatchEvent(new MouseEvent('contextmenu'))
const opened=!panel.hidden
const slider=root.querySelector('input[type=range]')
slider.value=51;slider.dispatchEvent(new Event('change'))
const saved=ui.poll().settings.startsWith('51,')
document.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape'}))
const closed=panel.hidden
ui.remove()
document.body.dataset.test=opened&&saved&&closed&&!host.isConnected?'PASS':'FAIL'
</script>`)
