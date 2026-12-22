const glyphs=[
 '<path fill="#ebc77c" d="M0-10 Q1-1 8 0 Q1 1 0 10 Q-1 1-8 0 Q-1-1 0-10"/><circle r="2" fill="#fff5dc"/>',
 '<circle r="5" fill="#e6b46d"/>'+Array.from({length:12},(_,i)=>'<path transform="rotate('+30*i+')" stroke="#e6b46d" stroke-width="1.2" d="M0 -6.4V-9"/>').join(''),
 '<path fill="#b1a1ea" d="M3-8A8 8 0 1 0 8 3A7 7 0 0 1 3-8"/><path fill="#eabe73" d="M4-6L5-4L7-3L5-2L4 0L3-2L1-3L3-4Z"/>',
 '<circle r="6.5" fill="#9085c9"/><path fill="#bde3dc" d="M-6-2Q-3-8 2-6L1-3L-2-2L0 2L-4 1ZM3 0L6 1L3 5L1 4Z"/><ellipse transform="rotate(-23)" rx="10" ry="2.6" stroke="#d7b574" fill="none"/>'
]
function orbitDial(url,paused){
 const raw=Buffer.from(url.split('base64,')[1].split('"')[0],'base64').toString()
 const rim=raw.slice(0,raw.indexOf('<g transform="rotate(-32)">')).replace('opacity=".45"','opacity=".26"')
 const paths=[[181,88,-32,128,14],[169,106,32,174,111],[152,76,86,103,36],[188,133,-9,221,197]].map(([a,b,angle,dur,offset],i)=>{
  const p='M'+a+' 0A'+a+' '+b+' 0 1 1 '+(-a)+' 0A'+a+' '+b+' 0 1 1 '+a+' 0Z'
  const move=paused?'':'<animateMotion path="'+p+'" begin="-'+offset+'s" dur="'+dur+'s" repeatCount="indefinite"/>'
  const fixed=paused?' transform="translate('+(i%2?-a:a)+' 0)"':''
  return '<g transform="rotate('+angle+')"><path d="'+p+'" stroke="#a194cd" stroke-width=".72" opacity=".28" stroke-dasharray="2 5" fill="none"/><g'+fixed+'>'+move+'<g opacity=".82" transform="rotate('+(-angle)+')">'+glyphs[i]+'</g></g></g>'
 }).join('')
 return svgUrl(rim+'</g>'+paths+'</svg>')
}
