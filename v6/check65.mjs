import {theme,defaults} from './settings65.mjs'
import assert from 'node:assert/strict'
import {writeFileSync} from 'node:fs'
const variant=(i,x)=>{const p=defaults.split(',');p[i]=x;return theme(p.join(','))}
assert.equal(variant(0,0),'')
assert.equal(variant(12,true),'')
assert(variant(1,50).includes('13.5%'))
for(const n of [9,10])assert.equal(variant(n,false).split(/image\/(png|webp)/).length,3)
for(const n of [2,8])assert.equal(variant(n,false).split('image/svg+xml').length,7)
assert(!variant(4,true).includes(Buffer.from('animateTransform').toString('base64')))
assert.throws(()=>variant(0,-1))
writeFileSync('controls/check.html','<!doctype html><style>.footer-A8ZvKV::before,.footer-A8ZvKV::after{content:"";background:white}'+theme(defaults)+'</style><div class="background-uNUrfY fade-AcMqqj"></div><main data-request-input-activity-root class="group/thread-scroll-layout"><div class="background-uNUrfY surface-nr8PSS"></div><section class="footer-A8ZvKV"><label data-thread-composer-backdrop><textarea data-composer-body></textarea></label></section></main><script>let el=document.querySelector("main"),s=getComputedStyle(el);const clear=()=>getComputedStyle(el).animationName==="none"&&["::before","::after"].every(p=>getComputedStyle(document.querySelector("section"),p).content==="none")&&[...document.querySelectorAll("div")].every(d=>getComputedStyle(d).opacity==="0")&&getComputedStyle(document.querySelector("textarea")).opacity==="1";const ok=clear()&&s.backgroundImage.includes("image/webp") && s.backgroundColor==="rgb(255, 255, 255)";document.body.className="dark";el.className="[container-name:home-main-content]";document.body.dataset.test=ok&&clear()&&s.backgroundColor==="rgb(18, 19, 46)"&&s.backgroundImage.split("image/svg+xml").length===8?"PASS":"FAIL"</script>')
console.log('settings OK')


