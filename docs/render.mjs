import {theme,defaults} from '../v6/settings65.mjs'
import {writeFileSync,mkdtempSync} from 'node:fs'
import {tmpdir} from 'node:os'
import {join,resolve} from 'node:path'
import {pathToFileURL} from 'node:url'
import {execFileSync} from 'node:child_process'
const tmp=mkdtempSync(join(tmpdir(),'court-docs-'))
for(const mode of ['dark','light']){
const file=join(tmp,mode+'.html')
writeFileSync(file,`<!doctype html><html class="${mode}" lang="zh"><meta charset="UTF-8"><style>
*{box-sizing:border-box}body{margin:0;font:18px 'Microsoft YaHei';color:#403553;--panel:#ffffffec;--edge:#9678b33d;--accent:#825db2}.dark body{color:#f5efff;--panel:#24243eef;--edge:#d9c8ff38;--accent:#dfc4ff}
main{height:100vh;display:grid;place-items:center;position:relative}
${theme(defaults)}
section{width:590px;text-align:center;margin-bottom:28px}
h1{font:72px Georgia;letter-spacing:4px;margin:10px 0}small{letter-spacing:8px;color:var(--accent)}
p{text-align:left;font-size:16px;margin:65px 0 0;background:var(--panel);border:1px solid var(--edge);border-radius:21px;padding:22px;box-shadow:0 12px 40px #25164b12}span{display:flex;justify-content:space-between;align-items:center;margin-top:32px;color:var(--accent)}b{background:var(--accent);color:var(--panel);border-radius:50%;padding:5px 10px}
aside{position:absolute;right:20px;top:18px;border:1px solid var(--edge);border-radius:30px;padding:5px 16px;font-size:14px;background:var(--panel)}
</style><main class="group/thread-scroll-layout" data-request-input-activity-root><aside>✦ 星庭</aside><section><small>星 庭</small><h1>StarCourt</h1><small style="font:13px Arial;letter-spacing:5px">CODEX · WINDOWS</small><p>今天想构建什么？<span>＋　 <b>↑</b></span></p></section></main></html>`)
execFileSync('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',['--headless=new','--no-first-run','--user-data-dir='+join(tmp,mode),'--window-size=1440,810','--hide-scrollbars','--virtual-time-budget=1800','--screenshot='+resolve('docs/'+mode+'.png'),pathToFileURL(file).href],{windowsHide:true,stdio:'ignore'})
}
