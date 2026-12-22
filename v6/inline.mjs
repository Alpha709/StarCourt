export function mountCourt(selector,initial){
 const node=document.createElement('div')
 node.id='starcourt-inline'
 const root=node.attachShadow({mode:'closed'})
 const style=document.createElement('style')
 style.textContent=`
 :host{position:fixed;z-index:48;font:13px system-ui;color:#54416b;--paper:#fffcff;--accent:#8358ab;--line:#9975ae55;app-region:no-drag;-webkit-app-region:no-drag}
 :host([night]){color:#ebe4ff;--paper:#211e37;--accent:#c9aafe}
 button{cursor:pointer;color:inherit;font:inherit;border:1px solid var(--line);background:var(--paper);border-radius:22px;padding:4px 13px;box-shadow:0 2px 8px #23134015}
 button:hover{color:var(--accent);border-color:currentColor}
 section{position:absolute;top:34px;right:0;background:var(--paper);border:1px solid var(--line);border-radius:16px;padding:16px;width:210px;box-shadow:0 10px 36px #2011312b}
 header,label{display:flex;align-items:center;justify-content:space-between;min-height:31px}
 header{font-weight:600;margin-bottom:8px}input{accent-color:var(--accent)}input[type=range]{width:96px}small{opacity:.76}
 `
 root.append(style)
 const make=(tag,parent,text='')=>{const e=document.createElement(tag);e.textContent=text;parent.append(e);return e}
 const button=make('button',root,'✦ 星庭')
 button.title='左键切换明暗 · 右键设置'
 const panel=make('section',root);panel.hidden=true
 const header=make('header',panel,'✦ 星庭设置')
 make('button',header,'×').onclick=()=>panel.hidden=true
 const values=initial.split(',')
 let dirty=false,toggle=false
 for(const [i,name,min,invert] of [[12,'启用星庭',null,true],[0,'浓度',0],[1,'龙娘',50],[2,'中央星盘'],[8,'背景繁星'],[9,'龙娘'],[10,'沉睡的小龙'],[4,'星光与角色动画',null,true]]){
  const row=make('label',panel),caption=make('span',row,name),input=make('input',row)
  if(min!=null){
   input.type='range';input.min=min;input.max=100;input.value=values[i]
   const update=()=>caption.textContent=name+' '+input.value+'%'
   update();input.oninput=update
  }else{input.type='checkbox';input.checked=(values[i].toLowerCase()==='true')!==!!invert}
  input.onchange=()=>{values[i]=min!=null?input.value:String(input.checked!==!!invert);dirty=true}
 }
 make('small',panel,'更改自动保存 · Esc 关闭')
 const night=()=>!!document.querySelector('html.dark,body.dark,html[data-theme=dark],body[data-theme=dark]')
 let busy=false,disposed=false,notice,finish,veil
 const sleep=ms=>new Promise(r=>setTimeout(r,ms))
 async function switchMode(){
  if(busy||disposed)return
  busy=true;panel.hidden=true;clearTimeout(notice)
  const was=night(),box=button.getBoundingClientRect()
  const x=box.left+box.width/2,y=box.top+box.height/2
  const radius=Math.ceil(Math.hypot(Math.max(x,innerWidth-x),Math.max(y,innerHeight-y)))+8
  const reduce=matchMedia('(prefers-reduced-motion: reduce)').matches
  let ok=false
  veil=document.createElement('div')
  veil.setAttribute('aria-hidden','true')
  veil.style.cssText='position:fixed;inset:0;pointer-events:none;z-index:2147483647;display:grid;place-items:center;overflow:hidden;background:'+ (was?'radial-gradient(ellipse at 45% 40%,#fff,#eee8ff)':'radial-gradient(ellipse at 45% 40%,#302654,#12132e)')
 const gold=was?'#ae7b36':'#f4d594'
 const field=make('div',veil)
 field.style.cssText='position:absolute;inset:6px;border:1px solid '+gold+'60;outline:1px solid '+gold+'38;outline-offset:4px;background:repeating-linear-gradient(45deg,transparent 0 89px,#a597d417 89px 90px),repeating-linear-gradient(135deg,transparent 0 89px,#a597d417 89px 90px)'
 for(let n=0;n<82;n++){
  const dust=make('i',field,n%7?'·':'✦')
  dust.style.cssText='position:absolute;color:'+gold+';font:normal '+(9+n%9)+'px Georgia;left:'+(n*61.803%99)+'%;top:'+(n*n*7.13%98)+'%;opacity:.46'
  if(!reduce&&n%7===0)dust.animate([{opacity:.2},{opacity:.95}],{duration:700+n*8,delay:-n*65,direction:'alternate',iterations:Infinity})
 }
 for(let n=0;n<3;n++){
  const ring=make('div',veil)
  ring.style.cssText='position:absolute;width:min('+(180+n*65)+'px,'+(40+n*12)+'vmin);aspect-ratio:1;border-radius:50%;border:1px '+(n===1?'dashed':'solid')+' '+gold+'55'
  const gem=make('span',ring,n===1?'☾':'✦')
  gem.style.cssText='position:absolute;left:50%;top:0;transform:translate(-50%,-50%);font:20px Georgia;color:'+gold
  if(!reduce)ring.animate([{transform:'rotate('+n*113+'deg)'},{transform:'rotate('+(n*113+(n===1?-90:90))+'deg)'}],{duration:3300+n*800,iterations:Infinity})
 }
  const star=make('span',veil,'✦')
  star.style.cssText='font:48px Georgia;color:'+(was?'#9470bc':'#ffe4a5')+';text-shadow:0 0 26px currentColor'
  const run=async(frames,ms)=>{
   if(disposed||reduce)return
   try{
    const anim=veil.animate(frames,{duration:ms,easing:'cubic-bezier(.3,0,.2,1)',fill:'forwards'})
    await Promise.race([anim.finished,sleep(ms+90)])
   }catch{}
  }
  try{
   document.body.append(veil)
   if(!reduce)star.animate?.([{opacity:.45,transform:'scale(.65) rotate(0deg)'},{opacity:1,transform:'scale(1) rotate(90deg)'}],{duration:780,iterations:Infinity,direction:'alternate'})
   await run([{clipPath:'circle(0px at '+x+'px '+y+'px)'},{clipPath:'circle('+radius+'px at '+x+'px '+y+'px)'}],480)
   if(disposed)return
   toggle=true
   await new Promise(resolve=>{
    const start=performance.now()
    const watch=setInterval(()=>{
     if(night()!==was){ok=true;finish()}
     else if(performance.now()-start>4300)finish()
    },45)
    finish=()=>{clearInterval(watch);finish=null;toggle=false;resolve()}
   })
   if(ok)await sleep(135)
   await run([{opacity:1,transform:'scale(1)'},{opacity:0,transform:'scale(1.055)'}],480)
  }finally{
   veil?.remove();veil=null;busy=false;toggle=false
   button.textContent=ok?'✦ 星庭':'未确认切换'
   if(!ok&&!disposed)notice=setTimeout(()=>button.textContent='✦ 星庭',2200)
  }
 }
 button.onclick=e=>{if(e.isTrusted)switchMode()}
 button.oncontextmenu=e=>{e.preventDefault();e.stopPropagation();panel.hidden=!panel.hidden}
 const outside=e=>{if(!e.composedPath().includes(node))panel.hidden=true}
 const escape=e=>{if(e.key==='Escape')panel.hidden=true}
 document.addEventListener('pointerdown',outside,true)
 document.addEventListener('keydown',escape,true)
 document.body.append(node)
 function align(){
  const box=Array.from(document.querySelectorAll(selector),el=>el.getBoundingClientRect()).find(r=>r.width>250&&r.height>180)
  node.hidden=!box
  if(!box)return
  node.style.right=Math.max(12,innerWidth-box.right+16)+'px'
  node.style.top=Math.max(48,box.top+10)+'px'
  node.toggleAttribute('night',!!document.querySelector('.dark:root,body.dark,html[data-theme=dark],body[data-theme=dark]'))
 }
 align()
 const timer=setInterval(align,400)
 return {poll(){
  const state={toggle,settings:dirty?values.join(','):null}
  toggle=dirty=false;return state
 },remove(){
  disposed=true;finish?.();veil?.remove();clearTimeout(notice)
  clearInterval(timer);document.removeEventListener('pointerdown',outside,true);document.removeEventListener('keydown',escape,true);node.remove()
 }}
}
