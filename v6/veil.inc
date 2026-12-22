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
