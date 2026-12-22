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
   await run([{opacity:1},{opacity:0}],420)
  }finally{
   veil?.remove();veil=null;busy=false;toggle=false
   button.textContent=ok?'✦ 星庭':'未确认切换'
   if(!ok&&!disposed)notice=setTimeout(()=>button.textContent='✦ 星庭',2200)
  }
 }
