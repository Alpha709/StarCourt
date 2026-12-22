import {readFileSync,writeFileSync,mkdtempSync} from 'node:fs'
import {join} from 'node:path'
import {tmpdir} from 'node:os'
import {pathToFileURL} from 'node:url'
import {execFileSync} from 'node:child_process'
const s=readFileSync('../StarCourt-V4.3.html','utf8')
const rig=s.slice(s.indexOf('const W=612'),s.indexOf('source.decode()')).replace('t*1.31','t*1.013').replace('v*.002','v*.002+.32*Math.sin(t*1.013)')
const dir=mkdtempSync(join(tmpdir(),'star-rig-')),file=join(dir,'frames.html')
writeFileSync(file,`<body><canvas></canvas><script>
const source=new Image(),surface=document.querySelector('canvas'),pen=surface.getContext('2d'),q=()=>({checked:true}),intensity={value:100},time=0
${rig}
source.onload=()=>{
initRig()
const c=document.createElement('canvas');c.width=560;c.height=686
const ctx=c.getContext('2d'),frames=[]
for(let n=0;n<96;n++){
 pose(n*2*Math.PI/1.013/96)
 ctx.clearRect(0,0,560,686);ctx.drawImage(surface,-26,-38)
 frames.push(c.toDataURL('image/webp',.94).split(',')[1])
}
document.body.textContent=frames.join('|')
}
source.src='${s.match(/id="original"[^>]*src="([^"]+)/)[1]}'
</script>`)
const html=execFileSync('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',['--headless=new','--no-first-run','--user-data-dir='+join(dir,'browser'),'--dump-dom',pathToFileURL(file).href],{encoding:'utf8',maxBuffer:60e6,windowsHide:true,stdio:['ignore','pipe','ignore']})
const frames=html.match(/<body>(UklG[^<]+)/)?.[1].split('|')
if(frames?.length!==96)throw Error('Frame render failed')
const num=(n,k=3)=>{let b=Buffer.alloc(k);b.writeUIntLE(n,0,k);return b}
const chunk=(type,b)=>Buffer.concat([Buffer.from(type),num(b.length,4),b,Buffer.alloc(b.length%2)])
const size=Buffer.concat([num(559),num(685)])
const parts=[Buffer.from('WEBP'),chunk('VP8X',Buffer.concat([num(18,4),size])),chunk('ANIM',Buffer.alloc(6))]
for(const frame of frames){
 let b=Buffer.from(frame,'base64'),data=[]
 for(let i=12;i<b.length;){let len=b.readUInt32LE(i+4),end=i+8+len+len%2;if(['ALPH','VP8 ','VP8L'].includes(b.toString('ascii',i,i+4)))data.push(b.subarray(i,end));i=end}
 parts.push(chunk('ANMF',Buffer.concat([Buffer.alloc(6),size,num(65),Buffer.from([2]),...data])))
}
writeFileSync('maiden.webp',chunk('RIFF',Buffer.concat(parts)))
console.log(new Set(frames).size,readFileSync('maiden.webp').length)
