# 验证「底部文字」新功能：字号可调、自动缩字、不改变图片总尺寸
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
Add-Type -AssemblyName System.Drawing

$Root = Split-Path -Parent $PSScriptRoot
$bin = Join-Path $Root 'MyBarcodeTool\bin\Release'
$out = Join-Path $Root 'dist\_verify\bottomtext'
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Path $out -Force | Out-Null

[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'System.Drawing.Common.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'zxing.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'ZXing.Windows.Compatibility.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'MyBarcodeTool.exe'))
$svc = $asm.GetType('MyBarcodeTool.BarcodeService')
$cat = $asm.GetType('MyBarcodeTool.BarcodeCatalog')
$genT = $asm.GetType('MyBarcodeTool.GenerateOptions')

function Gen($key, $text, $w, $h, $show, $size, $font, $pad) {
    $o = [Activator]::CreateInstance($genT)
    $o.Kind = $cat::Find($key); $o.Width = $w; $o.Height = $h; $o.Margin = 10
    $o.ForeColor = [System.Drawing.Color]::Black; $o.BackColor = [System.Drawing.Color]::White
    $o.ErrorCorrection = 'M'
    $o.ShowText = $show; $o.TextFontSize = $size; $o.TextFontFamily = $font; $o.TextPadding = $pad
    return $svc::Generate($text, $o)
}

$cases = @(
    @('01_off',           'code128', '1112222',                 420, 140, $false, 20, '微软雅黑', 6),
    @('02_size20',        'code128', '1112222',                 420, 140, $true,  20, '微软雅黑', 6),
    @('03_size36',        'code128', '1112222',                 420, 140, $true,  36, '微软雅黑', 6),
    @('04_size12',        'code128', '1112222',                 420, 140, $true,  12, '微软雅黑', 6),
    @('05_long_autoshrink','code128','XSCK2026092600007778ABCDEFGH', 420, 140, $true, 36, '微软雅黑', 6),
    @('06_cn_qr',         'qrcode',  'https://example.com/订单/20260926', 400, 400, $true, 20, '微软雅黑', 8),
    @('07_font_consolas', 'code128', '1112222',                 420, 140, $true,  24, 'Consolas', 10)
)
foreach ($c in $cases) {
    $img = Gen $c[1] $c[2] $c[3] $c[4] $c[5] $c[6] $c[7] $c[8]
    $img.Save((Join-Path $out ($c[0] + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)
    $ok = if ($img.Width -eq $c[3] -and $img.Height -eq $c[4]) { '尺寸符合' } else { '尺寸不符!' }
    Write-Host ("{0,-22} {1} x {2}  ({3})" -f $c[0], $img.Width, $img.Height, $ok)
    $img.Dispose()
}
Write-Host ("输出：" + $out)
