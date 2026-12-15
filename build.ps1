# ============================================================================
#  条码二维码工具 —— 一键构建与打包脚本
#  用法：  powershell -ExecutionPolicy Bypass -File build.ps1
#          powershell -ExecutionPolicy Bypass -File build.ps1 -SkipTests
#
#  流程：修正源文件编码 -> 编译 Release -> 生成-反解回环自检 -> 导出文档
#        -> 更新安装包工程 -> 构建 MSI/setup.exe -> 组装 dist（安装包 + 便携版 + 校验和）
# ============================================================================
param(
    [switch]$SkipTests,
    [switch]$CleanVerifyImages
)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$Root      = Split-Path -Parent $MyInvocation.MyCommand.Path
$Proj      = Join-Path $Root 'MyBarcodeTool'
$SetupDir  = Join-Path $Root '安装包'
$Dist      = Join-Path $Root 'dist'
$Tools     = Join-Path $Root 'tools'
$Sln       = Join-Path $Proj 'MyBarcodeTool.sln'

$MSBuild = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'
$DevEnv  = 'C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.com'

function Step([string]$text) { Write-Host ""; Write-Host ("=== " + $text + " ===") -ForegroundColor Cyan }
function Ok([string]$text)   { Write-Host ("  [OK] " + $text) -ForegroundColor Green }
function Warn([string]$text) { Write-Host ("  [!]  " + $text) -ForegroundColor Yellow }

# ---------------------------------------------------------------- 前置检查
Step '检查构建环境'
if (-not (Test-Path $MSBuild)) { throw "未找到 MSBuild：$MSBuild" }
if (-not (Test-Path $DevEnv))  { throw "未找到 devenv：$DevEnv" }
Ok 'Visual Studio 2022 构建工具可用'

# 版本号以 AppInfo.vb 为唯一来源
$appInfo = [System.IO.File]::ReadAllText((Join-Path $Proj 'AppInfo.vb'), [System.Text.Encoding]::UTF8)
if ($appInfo -notmatch 'AppVersion As String = "([^"]+)"') { throw '无法从 AppInfo.vb 读取版本号' }
$Version = $Matches[1]
Ok ("版本号：" + $Version)

# ---------------------------------------------------------------- 编码修正
Step '统一源文件编码为 带 BOM 的 UTF-8'
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$utf8    = New-Object System.Text.UTF8Encoding($false)
$fixed = 0
$bomTargets = @()
$bomTargets += (Get-ChildItem $Proj -Recurse -Include *.vb | Where-Object { $_.FullName -notmatch '\\obj\\|\\bin\\' })
if (Test-Path $Tools) { $bomTargets += (Get-ChildItem $Tools -Filter *.ps1 -File) }
foreach ($f in $bomTargets) {
    $b = [System.IO.File]::ReadAllBytes($f.FullName)
    if (-not ($b.Length -ge 3 -and $b[0] -eq 0xEF -and $b[1] -eq 0xBB -and $b[2] -eq 0xBF)) {
        [System.IO.File]::WriteAllText($f.FullName, [System.IO.File]::ReadAllText($f.FullName, $utf8), $utf8Bom)
        $fixed++
    }
}
Ok ("已修正 " + $fixed + " 个文件的 BOM")

# ---------------------------------------------------------------- 编译程序
Step '编译应用程序（Release）'
& $MSBuild (Join-Path $Proj 'MyBarcodeTool.vbproj') /t:Rebuild /p:Configuration=Release /v:minimal /nologo /clp:NoSummary
if ($LASTEXITCODE -ne 0) { throw '应用程序编译失败' }
$BinRelease = Join-Path $Proj 'bin\Release'
Ok ("输出：" + (Join-Path $BinRelease 'MyBarcodeTool.exe'))

# ---------------------------------------------------------------- 自检
if (-not $SkipTests) {
    Step '生成-反解回环自检（13 种码制）'
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $Tools 'test_roundtrip.ps1') -Bin $BinRelease
    if ($LASTEXITCODE -ne 0) { throw '回环自检未全部通过，已中止打包' }
    Ok '13 种码制全部通过'
} else {
    Warn '已跳过回环自检'
}

# ---------------------------------------------------------------- 导出文档
Step '导出《使用说明》《免责声明》（独立进程，避免锁定 exe）'
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $Tools 'gen_docs.ps1') -Bin $BinRelease -DestDir $SetupDir
if ($LASTEXITCODE -ne 0) { throw '文档导出失败' }

# ---------------------------------------------------------------- 安装包工程
Step '更新安装包工程（版本/厂商/快捷方式/文档/依赖）'
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $Tools 'patch-vdproj.ps1') -Stage 5
if ($LASTEXITCODE -ne 0) { throw '安装包工程更新失败' }

Step '构建安装包（Release）'
$buildLog = & $DevEnv $Sln '/rebuild' 'Release' 2>&1
$buildLog | Where-Object { $_ -match 'ERROR|error ' } | ForEach-Object { Write-Host ("  " + $_.ToString().Trim()) -ForegroundColor Red }
if ($LASTEXITCODE -ne 0) { throw '安装包构建失败' }
$msi = Join-Path $SetupDir 'Release\条码二维码工具.msi'
$exe = Join-Path $SetupDir 'Release\setup.exe'
if (-not (Test-Path $msi)) { throw "未生成 MSI：$msi" }
Ok ('MSI：' + $msi)

# ---------------------------------------------------------------- MSI 后处理
Step 'MSI 后处理：快捷方式改为标准快捷方式（图标取自 exe）'
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $Tools 'postprocess-msi.ps1') -Msi $msi -ExeName 'MyBarcodeTool.exe'
if ($LASTEXITCODE -ne 0) { throw 'MSI 后处理失败' }
Ok '快捷方式已指向真实 exe'

# ---------------------------------------------------------------- 组装 dist
Step '组装 dist 交付目录'
$pkgName = '条码二维码工具_v' + $Version + '_安装包'
$portName = '条码二维码工具_v' + $Version + '_便携版'
$pkgDir = Join-Path $Dist $pkgName
$portDir = Join-Path $Dist $portName
foreach ($d in @($pkgDir, $portDir)) {
    if (Test-Path $d) { Remove-Item $d -Recurse -Force }
    New-Item -ItemType Directory -Path $d -Force | Out-Null
}

Copy-Item $msi $pkgDir -Force
if (Test-Path $exe) { Copy-Item $exe $pkgDir -Force }
Copy-Item (Join-Path $SetupDir '使用说明.txt') $pkgDir -Force
Copy-Item (Join-Path $SetupDir '免责声明.txt') $pkgDir -Force
Ok ("安装包目录：" + $pkgDir)

$portFiles = @('MyBarcodeTool.exe', 'MyBarcodeTool.exe.config', 'zxing.dll', 'zxing.presentation.dll',
               'ZXing.Windows.Compatibility.dll', 'System.Drawing.Common.dll', 'app.ico')
foreach ($f in $portFiles) {
    $src = Join-Path $BinRelease $f
    if (-not (Test-Path $src)) {
        if ($f -eq 'app.ico') { $src = Join-Path $Proj 'app.ico' } else { throw "便携版缺少文件：$f" }
    }
    Copy-Item $src $portDir -Force
}
Copy-Item (Join-Path $SetupDir '使用说明.txt') $portDir -Force
Copy-Item (Join-Path $SetupDir '免责声明.txt') $portDir -Force
@(
    '条码二维码工具 v' + $Version + ' 便携版（免安装）'
    ''
    '1. 解压到任意文件夹（路径建议不含特殊字符）。'
    '2. 双击 MyBarcodeTool.exe 运行。'
    '3. 运行环境：Windows 7 SP1 / 10 / 11，需已安装 Microsoft .NET Framework 4.7.2 或更高版本。'
    '4. 首次启动会显示《免责声明》，勾选同意后方可使用。'
    '5. 详细用法请查看同目录下的《使用说明.txt》。'
) -join "`r`n" | Set-Content (Join-Path $portDir '便携版说明.txt') -Encoding UTF8

$zip = Join-Path $Dist ($portName + '.zip')
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $portDir '*') -DestinationPath $zip -CompressionLevel Optimal
Remove-Item $portDir -Recurse -Force
Ok ("便携版：" + $zip)

# ---------------------------------------------------------------- 校验和
Step '生成 SHA256 校验和'
$lines = @()
foreach ($f in (Get-ChildItem $pkgDir -File | Sort-Object Name)) {
    $h = (Get-FileHash $f.FullName -Algorithm SHA256).Hash.ToLower()
    $lines += ($h + '  ' + $pkgName + '\' + $f.Name)
}
$h = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLower()
$lines += ($h + '  ' + (Split-Path $zip -Leaf))
$lines | Set-Content (Join-Path $Dist 'SHA256SUMS.txt') -Encoding UTF8
Ok 'dist\SHA256SUMS.txt'

if ($CleanVerifyImages) {
    $verify = Join-Path $Dist '_verify'
    if (Test-Path $verify) { Remove-Item $verify -Recurse -Force }
}

Step '打包完成'
Write-Host ("  版本      ：" + $Version)
Write-Host ("  安装包    ：" + $pkgDir)
Write-Host ("  便携版    ：" + $zip)
Write-Host ("  校验和    ：" + (Join-Path $Dist 'SHA256SUMS.txt'))
Write-Host ""
Write-Host ($lines -join "`r`n")
