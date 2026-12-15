# 生成 -> 反解 回环测试：覆盖全部 13 种码制，并分别验证「底部文字 关 / 开」两种情况
param(
    [string]$Bin,
    [string]$Out
)
$Root = Split-Path -Parent $PSScriptRoot
if (-not $Bin) { $Bin = Join-Path $Root 'MyBarcodeTool\bin\Release' }
if (-not $Out) { $Out = Join-Path $Root 'dist\_verify\roundtrip' }
$ErrorActionPreference = 'Stop'
$OutputEncoding = [System.Text.Encoding]::UTF8
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$out = $Out
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Path $out -Force | Out-Null

Add-Type -AssemblyName System.Drawing
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'System.Drawing.Common.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'zxing.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'ZXing.Windows.Compatibility.dll'))
$asm = [System.Reflection.Assembly]::LoadFrom((Join-Path $Bin 'MyBarcodeTool.exe'))

$svc     = $asm.GetType('MyBarcodeTool.BarcodeService')
$cat     = $asm.GetType('MyBarcodeTool.BarcodeCatalog')
$content = $asm.GetType('MyBarcodeTool.BarcodeContent')
$genT    = $asm.GetType('MyBarcodeTool.GenerateOptions')
$decT    = $asm.GetType('MyBarcodeTool.DecodeOptions')
if (-not $svc -or -not $cat) { throw '无法加载 MyBarcodeTool 类型' }

$kinds = $cat::Kinds
Write-Host ("开始回环测试：{0} 种码制 × 2 种底文字模式" -f $kinds.Count)
Write-Host ('-' * 96)

function Get-Short($s) {
    if ($null -eq $s) { return '<空>' }
    $t = [string]$s
    if ($t.Length -le 46) { return $t }
    return $t.Substring(0, 46) + '…'
}

function Expected-Text($key, $normalized) {
    switch ($key) {
        'codabar' {
            $s = $normalized
            if ($s.Length -gt 1 -and 'ABCD'.Contains($s.Substring(0,1)) -and 'ABCD'.Contains($s.Substring($s.Length-1,1))) {
                return $s.Substring(1, $s.Length - 2)
            }
            return $s
        }
        default { return $normalized }
    }
}

$pass = 0; $fail = 0; $total = 0
foreach ($showText in @($false, $true)) {
    Write-Host ("--- 底部文字：" + $(if ($showText) { '开启（默认字号 20px）' } else { '关闭' }) + " ---")
    foreach ($k in $kinds) {
        $total++
        $opt = [Activator]::CreateInstance($genT)
        $opt.Kind = $k
        if ($k.TwoDimensional) { $opt.Width = 400; $opt.Height = 400 }
        else { $opt.Width = 420; $opt.Height = 140 }
        $opt.Margin = 10
        $opt.ForeColor = [System.Drawing.Color]::Black
        $opt.BackColor = [System.Drawing.Color]::White
        $opt.ErrorCorrection = 'M'
        $opt.ShowText = $showText
        $opt.TextFontSize = 20
        $opt.TextPadding = 6

        $text = [string]$k.Sample
        $problem = $content::Validate($k, $text)
        if ($problem) {
            Write-Host ("[校验失败] {0,-22} {1}" -f $k.Name, $problem) -ForegroundColor Red
            $fail++; continue
        }
        $norm = $content::Normalize($k, $text)

        try {
            $bmp = $svc::Generate($norm, $opt)
        } catch {
            Write-Host ("[生成异常] {0,-22} {1}" -f $k.Name, $_.Exception.InnerException.Message) -ForegroundColor Red
            $fail++; continue
        }

        $suffix = ''
        if ($showText) { $suffix = '_text' }
        $bmp.Save((Join-Path $out ($k.Key + $suffix + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)

        $dopt = [Activator]::CreateInstance($decT)
        $dopt.TryHarder = $true; $dopt.AutoRotate = $true; $dopt.TryInverted = $true
        $dopt.MultiCode = $false; $dopt.CharacterSet = ''

        $ms = [long]0
        $hits = $svc::Decode($bmp, $dopt, [ref]$ms)
        $got = ''
        if ($hits -and $hits.Count -gt 0) { $got = [string]$hits[0].Text }

        $expect = Expected-Text $k.Key $norm
        $ok = $false
        if ($got -eq $expect) { $ok = $true }
        elseif ($k.Key -in @('ean13','ean8','upca','upce') -and $got.Length -ge $expect.Length -and $got.StartsWith($expect)) { $ok = $true }

        # 同时校验输出尺寸是否严格等于所设尺寸
        $wantW = $opt.Width; $wantH = $opt.Height
        $sizeOk = ($bmp.Width -eq $wantW -and $bmp.Height -eq $wantH)
        if (-not $sizeOk) { $ok = $false }

        $size = "{0}x{1}" -f $bmp.Width, $bmp.Height
        if ($ok) {
            $pass++
            Write-Host ("[通过] {0,-22} {1,9}  {2,4}ms  内容: {3}" -f $k.Name, $size, $ms, (Get-Short $got))
        } else {
            $fail++
            $why = if (-not $sizeOk) { "尺寸应为 ${wantW}x${wantH}" } else { "期望: $(Get-Short $expect)  实际: $(Get-Short $got)" }
            Write-Host ("[失败] {0,-22} {1,9}  {2,4}ms  {3}" -f $k.Name, $size, $ms, $why) -ForegroundColor Red
        }
        $bmp.Dispose()
    }
}

Write-Host ('-' * 96)
Write-Host ("回环测试结果：通过 {0} / {1}，失败 {2}" -f $pass, $total, $fail)
Write-Host ("测试图片目录：$out")
if ($fail -gt 0) { exit 1 } else { exit 0 }
