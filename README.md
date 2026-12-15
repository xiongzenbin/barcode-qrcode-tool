# 条码二维码工具

<p align="center">
  <img src="docs/screenshots/icon.png" width="96" alt="应用图标">
</p>

一个免费的 Windows 桌面工具，用来 **生成 / 批量生成 / 识别** 条码与二维码。

- **版本**：v2.0.2
- **开发者**：熊正斌　`18970091560@189.cn`
- **运行环境**：Windows 7 SP1 / 10 / 11（32 位或 64 位），.NET Framework 4.7.2 或更高
- **技术栈**：VB.NET WinForms · ZXing.Net 0.16.11
- **隐私**：全部功能在本机离线完成，不联网、不上传、不收集任何数据

![主界面](docs/screenshots/generate.png)

## 功能特性

### 生成条码 / 二维码

- **13 种码制**：
  - 二维码族（支持中文）：QR Code、Data Matrix、PDF417、Aztec
  - 一维码：Code 128、Code 39、Code 93、Codabar、ITF、EAN-13、EAN-8、UPC-A、UPC-E
- **内容校验**：按码制检查内容格式并给出中文提示（如 EAN-13 需 12/13 位数字、ITF 需偶数位数字、Code 128 仅支持 ASCII 等）
- **可调参数**：输出尺寸、静区边距、前景色 / 背景色、QR 纠错级别（L/M/Q/H）
- **底部文字**（码下方印出的内容文字）：
  - 一维码**默认开启**，二维码**默认关闭**，可手动切换
  - 字号 8–72 px、字体可选（微软雅黑 / 宋体 / 黑体 / 楷体 / Arial / Consolas）、与码间距 0–60 px
  - 内容过长时**自动逐级缩小字号**直到放得下，缩到 8 px 仍放不下才用省略号截断
  - 文字画在图片内部，**不改变图片总尺寸**
- **预览**：放大 + / 缩小 − / 适应窗口 / 实际大小（100%），双击在「适应窗口 ↔ 实际大小」之间切换
- **输出**：复制图片到剪贴板、另存为 PNG / JPG / BMP / GIF / TIFF

### 批量生成

- 数据源：文本文件（UTF-8 / ANSI 自动识别）或直接粘贴，**每行一条**；空行与 `#` 开头的行跳过
- 输出目录不存在会自动创建
- 命名模板：`{序号}_{内容}`、`{内容}`、`{序号}_{类型}_{内容}`、`{类型}_{序号}_{内容}`、`{序号}`
- 可**取消**、实时进度与成功/失败计数、**失败清单可导出 CSV**
- 沿用生成页的码制、尺寸、边距、配色与底部文字设置，输出 PNG

### 识别 / 解码

- 三种加图方式：多选文件、**拖拽到窗口**、剪贴板图片
- 识别选项：深度识别、自动旋转、反色识别、每图多码、字符集（自动 / UTF-8 / GB18030 / GBK / ISO-8859-1）
- 结果表格：文件名 · 码类型 · 识别内容 · 耗时
- 双击结果行打开原图；右键可复制内容、复制整行、打开图片位置、移除该行
- 导出 CSV（完整转义、UTF-8 BOM，Excel 打开不乱码）或制表符文本；一键复制全部内容

### 其他

- **设置自动记忆**：码制、尺寸、边距、配色、底部文字、识别选项、目录、窗口位置等
- **首次启动**强制确认《免责声明》，同意后才可进入
- **界面**：菜单栏 + 三个选项卡 + 状态栏，自适应布局
- **快捷键**：`Ctrl+Enter` 生成 · `Ctrl+S` 另存 · `Ctrl+O` 识别 · `F1` 使用说明 · `F5` 重置 · `Delete` 删除选中结果行
- 运行日志：`%APPDATA%\条码二维码工具\logs\`

## 界面截图

| 生成 | 识别 |
|---|---|
| ![生成](docs/screenshots/generate.png) | ![识别](docs/screenshots/decode.png) |

| 批量生成 | 关于 |
|---|---|
| ![批量](docs/screenshots/batch.png) | ![关于](docs/screenshots/about.png) |

| 使用说明 | 免责声明 |
|---|---|
| ![使用说明](docs/screenshots/usage.png) | ![免责声明](docs/screenshots/disclaimer.png) |

### 底部文字字号可调

| 36 px | 长内容自动缩小字号 |
|---|---|
| ![36px](docs/screenshots/bottomtext-36px.png) | ![自动缩字](docs/screenshots/bottomtext-autoshrink.png) |

## 下载安装

前往 [Releases](../../releases/latest) 下载：

| 文件 | 说明 |
|---|---|
| `条码二维码工具.msi` / `setup.exe` | 安装版 |
| `条码二维码工具_v2.0.2_便携版.zip` | 绿色免安装版，解压双击 `MyBarcodeTool.exe` 即可 |

安装版特点：

- **纯用户级安装**，装到 `%LOCALAPPDATA%\Programs\条码二维码工具`，**不需要管理员权限**
- 开始菜单程序组 + 桌面快捷方式各一个（图标取自程序本身）
- 会在「程序和功能」中登记，可直接卸载
- 附《使用说明》《免责声明》两份文本到程序目录

## 从源码构建

### 环境要求

- Visual Studio 2022（含 .NET Framework 4.7.2 开发包）
- 扩展：**Microsoft Visual Studio Installer Projects**（用于构建 `.vdproj` 安装包工程）
- PowerShell 5.1

### NuGet 包还原

`MyBarcodeTool/packages` 体积较大（约 79 MB），**未纳入版本库**。首次构建前请先还原：

- 用 Visual Studio 打开 `MyBarcodeTool/MyBarcodeTool.sln` 会自动还原；或
- 执行 `nuget restore MyBarcodeTool\MyBarcodeTool.sln`

依赖：ZXing.Net 0.16.11、ZXing.Net.Bindings.Windows.Compatibility 0.16.14、System.Drawing.Common 9.0.10、NETStandard.Library 2.0.3、Microsoft.NETCore.Platforms 1.1.0。

### 一键构建与打包

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

脚本依次完成：统一源文件编码（带 BOM 的 UTF-8）→ 编译 Release → **生成-反解回环自检**（13 种码制 × 底部文字 开/关 = 26 项）→ 导出《使用说明》《免责声明》→ 更新安装包工程 → 构建 MSI / setup.exe → 组装 `dist` → 生成 SHA256。

> 说明：`tools/patch-vdproj.ps1` 负责把安装包工程按当前版本号升级（产品名、版本、ProductCode 派生、快捷方式、文档、依赖清理等）；`tools/postprocess-msi.ps1` 对生成的 MSI 做两处修正——把快捷方式从「播发式」改成标准快捷方式（否则 Windows 会显示安装在 `%APPDATA%\Microsoft\Installer` 里的通用启动器图标），并把 `Icon_` 置空让图标取自 exe。详细原因见脚本内注释。

## 目录结构

```
MyBarcodeTool/                 VB.NET 工程
  ├─ Form1.vb / .Designer.vb   主窗体（生成 / 识别 / 批量 三个选项卡）
  ├─ Form2.vb                  使用说明窗口
  ├─ Form3.vb                  关于窗口
  ├─ Form4.vb                  免责声明窗口（首次启动确认）
  ├─ BarcodeService.vb         生成 / 识别核心（ZXing 封装 + 底部文字绘制）
  ├─ BarcodeContent / Catalog  13 种码制目录与内容校验
  ├─ AppInfo.vb                应用信息（名称 / 版本 / 开发者）——版本号唯一来源
  ├─ AppSettings.vb            配置读写 + 日志
  ├─ AppTexts.vb               免责声明 / 使用说明正文
  ├─ ApplicationEvents.vb      首次启动的免责声明确认
  └─ app.ico                   应用图标

安装包/                        安装包工程（vdproj）与随包文档
tools/                         构建辅助脚本（回环测试、UI 冒烟、MSI 后处理等）
docs/screenshots/              README 用截图
dist/                          构建产物（已 .gitignore，由 build.ps1 生成）
build.ps1                      一键构建与打包脚本
```

## 自动化验证

| 脚本 | 作用 |
|---|---|
| `tools/test_roundtrip.ps1` | 13 种码制「生成 → 反解」回环测试，底部文字关/开两种模式，并校验输出尺寸（26 项） |
| `tools/ui_smoke.ps1` | 启动程序、切选项卡、打开各对话框并截图（UI 冒烟） |
| `tools/verify_bottomtext.ps1` | 底部文字：字号、自动缩字、尺寸不变 |
| `tools/inspect-msi.ps1` | 检查 MSI 的产品信息 / 文件表 / 快捷方式表 |

## 开发

- **开发者**：熊正斌
- **邮箱**：18970091560@189.cn

## 免责声明

本软件为免费工具，按「现状」提供，不作任何形式的明示或默示担保；请自行验证生成结果，并在正式印刷或批量使用前进行实际扫码测试。本软件全程在本机离线运行，不联网、不上传、不收集任何用户数据。

完整条款见 [安装包/免责声明.txt](安装包/免责声明.txt)，或程序内「帮助 → 免责声明」。
