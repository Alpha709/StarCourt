import {readFileSync,writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
import {join} from 'node:path'
process.chdir(import.meta.dirname)
const chat='group/thread-scroll-layout',home='[container-name:home-main-content]'
if(process.argv[2]){
 const bundle=readFileSync(join(process.argv[2],'webview.asar'))
 for(const token of [chat,home,'data-request-input-activity-root']){
   assert(bundle.includes(token),token)
   console.log('Found',token)
 }
}
let seed=709
const rand=()=> (seed=seed*16807%2147483647)/2147483647
const dots=Array.from({length:320},(_,i)=>{
 const x=Math.floor(rand()*680),y=Math.floor(rand()*480)
 return '<g transform="translate('+x+' '+y+')" opacity="'+(.18+rand()*.57).toFixed(2)+'">'+
 (i%21?'<circle r="'+(.4+rand()*.7).toFixed(2)+'"/>':'<path d="M0 -5 Q.5 -.5 4 0 Q.5 .5 0 5 Q-.5 .5 -4 0 Q-.5 -.5 0 -5"/>')+'</g>'
}).join('')
function field(color){
 const svg='<svg xmlns="http://www.w3.org/2000/svg" width="680" height="480" fill="'+color+'">'+dots+'</svg>'
 return 'url("data:image/svg+xml;base64,'+Buffer.from(svg).toString('base64')+'")'
}
const host=':is([data-request-input-activity-root][class~="'+chat+'"],[class~="'+home+'"])'
const css=host+'{background-image:'+field('#ac8aca')+',radial-gradient(ellipse at 48% 44%,#fff 30%,#f5f2ff)!important}\n:is(.dark,[data-theme="dark"]) '+host+'{background-image:'+field('#f5dbab')+',radial-gradient(ellipse at 50% 92%,#211f49,#12132e 70%)!important}'
writeFileSync('starcourt.css',css)
const template=readFileSync('fixture.html','utf8')
writeFileSync('preview.html',template.replace('/*theme*/',css).replaceAll('@chat',chat).replaceAll('@home',home))
const art=readFileSync('../StarCourt-V4.3.html','utf8')
 .replace('</style>','header,h1,article,section{display:none!important}main{height:100dvh!important}</style>')
 .replace('</script>',`
body.classList.add('clean')
window.addEventListener('message',e=>{
 if(e.source!==parent || e.data?.type!=='starcourt')return
 body.classList.toggle('dark',!!e.data.dark)
 if(playing!==e.data.motion)toggle()
 draw()
 parent.postMessage({type:'painted',dark:body.classList.contains('dark'),height:q('main').offsetHeight},'*')
})
parent.postMessage({type:'ready'},'*')
</script>`)
writeFileSync('scene.html',art)
// CSS-only renderer for hosts that cannot embed the full animated scene.
function imageData(id){
 const data=art.match(new RegExp('<img id="'+id+'"[^>]*src="(data:image/png;base64,[^"]+)"'))?.[1]
 assert(data,id)
 return 'url("'+data+'")'
}
const ticks=Array.from({length:96},(_,i)=>'<path transform="rotate('+i*3.75+')" d="M0 -219v-'+(i%8?4:12)+'"/>').join('')
const orbits=[-32,32,90].map((a,i)=>'<g transform="rotate('+a+')"><ellipse rx="178" ry="91" stroke-dasharray="3 6"/><circle cx="178" r="'+(4+i)+'" fill="#c9a668"/></g>').join('')
const dial='<svg xmlns="http://www.w3.org/2000/svg" viewBox="-240 -240 480 480"><g fill="none" stroke="#a699ce" opacity=".45"><animateTransform attributeName="transform" type="rotate" from="0" to="360" dur="240s" repeatCount="indefinite"/><circle r="218"/><circle r="212"/><circle r="186"/>'+ticks+orbits+'</g></svg>'
const layers=[imageData('original'),imageData('sleep'),'url("data:image/svg+xml;base64,'+Buffer.from(dial).toString('base64')+'")',field('#b9a1cc'),'radial-gradient(ellipse at 48% 44%, transparent 30%, #8875ca18)']
const sizes=(a,b)=>'min(27%, '+a+'vh) auto,min(16%, '+b+'vh) auto,52% 78%,680px 480px,100% 100%'
writeFileSync('embedded.css',`
${host}{
 background-color:#fff;

 background-image:${layers.join(',')}!important;
 background-size:${sizes(49,25)};
 background-repeat:no-repeat,no-repeat,no-repeat,repeat,no-repeat;
 background-position:right bottom,2% 96%,42% 44%,0 0,center;
}
:is(.dark,[data-theme="dark"]) ${host}{
 background-color:#12132e;

}
@media(prefers-reduced-motion:reduce){
 ${host}{background-size:min(27%,49vh) auto,min(16%,25vh) auto,0 0,680px 480px,100% 100%}
}
`)
const demo=template.split('<script>')[0]
 .replace('/*theme*/',readFileSync('embedded.css','utf8'))
 .replaceAll('@chat',chat).replaceAll('@home',home)
 .replace(/<iframe.*?<\/iframe>/,'')
 .replace(/<aside>.*?<p>独立预览区/,'<button id="mode" title="左键切换明暗，右键设置">✦ 星庭</button><div id="settings" hidden><button id="restore">恢复默认</button></div><aside><p>独立预览区')
 .replace('V6 · 本地布局模拟','V6.3 · CSS 分层测试')
 .replace('</style>', '#mode,#settings{position:fixed;right:calc(20% + 14px);top:14px;background:#8270ad24;z-index:3}#settings{top:56px;border-radius:20px}main{transition:color .3s}section{width:58%}</style>')
writeFileSync('layers.html',demo+`<script>
const main=document.querySelector('main'),root=document.documentElement
const bg=el=>getComputedStyle(el).backgroundImage
mode.onclick=()=>root.classList.toggle('dark')
mode.oncontextmenu=e=>{e.preventDefault();settings.hidden=!settings.hidden}
restore.onclick=()=>{
 skin.sheet.disabled=!skin.sheet.disabled
 restore.textContent=skin.sheet.disabled?'启用星庭':'恢复默认'
 settings.hidden=true
}
route.onclick=()=>{
 const home=main.className==='@chat'
 main.className=home?'@home':'@chat'
 main.toggleAttribute('data-request-input-activity-root',!home)
 route.textContent=home?'返回对话':'新聊天'
}
const day=bg(main)
mode.click();route.click()
const ok=day.includes('data:image/png')&&getComputedStyle(main).backgroundColor==='rgb(18, 19, 46)'&&bg(main).includes('data:image/svg+xml')&&bg(document.querySelector('aside'))==='none'
restore.click()
const clean=bg(main)==='none'
restore.click();mode.click();route.click()
root.dataset.test=ok&&clean&&day===bg(main)?'PASS':'FAIL'
</script></html>`.replaceAll('@chat',chat).replaceAll('@home',home))


