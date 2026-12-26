<div align="center">

# ✦ 星庭 · StarCourt

为 Windows 版 Codex 点亮一片会呼吸的星空

### [⬇ 下载 Windows x64 便携版 · v1.0.1](https://github.com/Alpha709/StarCourt/releases/download/v1.0.1/StarCourt-v1.0.1-win-x64.zip)

**14.6 MiB · 免编译**　|　需安装 Node.js 24　|　[查看最新发布](https://github.com/Alpha709/StarCourt/releases/latest)

[日与夜](#日与夜)　·　[动态预览](#动态预览)　·　[安装](#安装)　·　[许可](#许可)

<picture>
  <source media="(prefers-color-scheme: light)" srcset="docs/light.png">
  <img src="docs/dark.png" alt="星庭主题，星盘与白龙环绕聊天区" width="100%">
</picture>

**Windows x64**　 /　 **Codex Desktop**　 /　 **MIT · Code**

</div>

## 日与夜

| 白昼星庭 | 永夜星庭 |
| :---: | :---: |
| [![白昼，浅紫星轨与金色日轮](docs/light.png)](docs/light.png) | [![永夜，靛蓝天空与弯月](docs/dark.png)](docs/dark.png) |

封面用实际主题样式搭配示例界面渲染。点击图片可看大图。

<img align="right" width="170" src="v6/maiden.webp" alt="白龙少女的发梢、翼尖与衣袖随呼吸轻动">

## 动态预览

左上角的龙形星座逐颗明灭。沿着星盘看，Luna 每 103 秒绕行一圈，Astra 需要 128 秒，Sol 需要 174 秒，最外侧的时间节奏由 Terral 的 221 秒长周期拉开。

右上角 **✦ 星庭** 左键展开星幕并切换明暗，右键打开设置。想先看动效，可以从仓库根目录运行以下命令，在浏览器里体验模拟界面，无需启动 Codex。

~~~powershell
Push-Location .\v6
node .\preview-orbits.mjs
Start-Process .\StarCourt-Preview.html
Pop-Location
~~~

<br clear="all">

## 安装

> [!WARNING]
> 星庭是非官方主题。启动器会在 Codex 运行期间打开本机调试端口，其他本地程序可能借此访问已登录的页面。请仅在可信电脑上使用，按 **Ctrl + Q** 完全退出以关闭端口。

### 便携版

需要 Windows x64、Microsoft Store 版 Codex 和默认路径安装的 [Node.js 24](https://nodejs.org/zh-cn/download)。启动器未签名，使用 Windows PowerShell 运行本地脚本。

1. [下载 StarCourt v1.0.1](https://github.com/Alpha709/StarCourt/releases/download/v1.0.1/StarCourt-v1.0.1-win-x64.zip)，完整解压到可写目录，保留 **controls** 文件夹。
2. 保存工作，按 **Ctrl + Q** 完全退出 Codex。
3. 双击解压目录里的 **StarCourtLauncher.exe**。左键点击右上角的 **✦ 星庭** 切换明暗，右键打开设置。

**从 v1.0.0 升级**　新版修复了 Skydive 缺少程序包标识的问题。退出后可将旧版的 **controls/preferences.txt** 复制到新版本相同位置，并更新桌面快捷方式。

<details>
<summary>从源码构建</summary>

另需 PowerShell 7 和 .NET Framework 4.x。在源码根目录运行以下命令。

~~~powershell
.\v6\build-daily.ps1
~~~

完全退出 Codex 后，双击 **v6/StarCourtLauncher.exe**。旧版测试脚本有计时和自动重启逻辑。

</details>

<details>
<summary>切换失败、日志和恢复原版</summary>

主题切换依赖客户端命令面板。若面板停留在搜索结果，按 Esc 关闭，等聊天区加载完成后重试。启动器所在目录下的 <code>StarCourt.log</code> 记录运行日志，<code>controls/preferences.txt</code> 保存偏好设置。反馈问题前请删去私人信息。

完全退出后从官方 Codex 图标启动即可恢复原版。若要移除星庭，删除自行创建的快捷方式和项目副本。

</details>

## 许可

[MIT](LICENSE) 适用于项目代码，允许修改、分发与商用，请保留许可声明。AI 辅助生成的插画、动画和预览图适用[素材说明](ARTWORK.md)。本项目与 OpenAI 无官方关联。
