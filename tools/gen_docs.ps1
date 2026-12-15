# 从已编译的程序集导出《使用说明》《免责声明》文本，保证与程序内显示完全一致。
param(
    [string]$Bin,
    [string]$DestDir
)
$Root = Split-Path -Parent $PSScriptRoot
if (-not $Bin) { $Bin = Join-Path $Root 'MyBarcodeTool\bin\Release' }
if (-not $DestDir) { $DestDir = Join-Path $Root '安装包' }
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

[void][System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'System.Drawing.Common.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'zxing.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'ZXing.Windows.Compatibility.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'MyBarcodeTool.exe'))
$texts = $asm.GetType('MyBarcodeTool.AppTexts')
if (-not $texts) { throw '未找到 MyBarcodeTool.AppTexts' }

$usage = [string]$texts::Usage
$disc = [string]$texts::Disclaimer
$enc = New-Object System.Text.UTF8Encoding($true)

New-Item -ItemType Directory -Path $DestDir -Force | Out-Null
[System.IO.File]::WriteAllText((Join-Path $DestDir '使用说明.txt'), $usage, $enc)
[System.IO.File]::WriteAllText((Join-Path $DestDir '免责声明.txt'), $disc, $enc)
Write-Host ("已生成：{0}\使用说明.txt（{1} 字）" -f $DestDir, $usage.Length)
Write-Host ("已生成：{0}\免责声明.txt（{1} 字）" -f $DestDir, $disc.Length)
