# 验证：如何关掉 ZXing 内置底部文字 + 自定义字号
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
Add-Type -AssemblyName System.Drawing

$Root = Split-Path -Parent $PSScriptRoot
$bin = Join-Path $Root 'MyBarcodeTool\bin\Release'
$out = Join-Path $Root 'dist\_verify\probe'
New-Item -ItemType Directory -Path $out -Force | Out-Null

[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'System.Drawing.Common.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'zxing.dll'))
[void][System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'ZXing.Windows.Compatibility.dll'))

$zx = [System.Reflection.Assembly]::LoadFrom((Join-Path $bin 'zxing.dll'))
$Fmt = $zx.GetType('ZXing.BarcodeFormat')

function MakeWriter($pure, $fontPt) {
    $w = New-Object ZXing.Windows.Compatibility.BarcodeWriter
    $w.Format = [Enum]::Parse($Fmt, 'CODE_128')
    $o = New-Object ZXing.Common.EncodingOptions
    $o.Width = 420; $o.Height = 140; $o.Margin = 10
    $o.PureBarcode = $pure
    $w.Options = $o
    if ($fontPt -gt 0) {
        $r = New-Object ZXing.Rendering.BitmapRenderer
        $r.TextFont = New-Object System.Drawing.Font('Microsoft YaHei UI', $fontPt, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Point)
        $w.Renderer = $r
    }
    return $w
}

foreach ($case in @(@('e_pure_true', $true, 0), @('f_pure_false', $false, 0), @('g_font_20pt', $false, 20), @('g_font_28pt', $false, 28))) {
    $img = (MakeWriter $case[1] $case[2]).Write('1112222')
    $img.Save((Join-Path $out ($case[0] + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)
    Write-Host ("{0} -> {1}x{2}" -f $case[0], $img.Width, $img.Height)
    $img.Dispose()
}

# h) 自定义渲染器：完全不画文字
$src = @'
using System.Drawing;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;
public class BareRenderer : IBarcodeRenderer<Bitmap>
{
    public Color Foreground { get; set; }
    public Color Background { get; set; }
    public BareRenderer() { Foreground = Color.Black; Background = Color.White; }
    public Bitmap Render(BitMatrix matrix, BarcodeFormat format, string content)
    { return Render(matrix, format, content, null); }
    public Bitmap Render(BitMatrix matrix, BarcodeFormat format, string content, EncodingOptions options)
    {
        var bmp = new Bitmap(matrix.Width, matrix.Height);
        for (int y = 0; y < matrix.Height; y++)
            for (int x = 0; x < matrix.Width; x++)
                bmp.SetPixel(x, y, matrix[x, y] ? Foreground : Background);
        return bmp;
    }
}
'@
Add-Type -TypeDefinition $src -ReferencedAssemblies @((Join-Path $bin 'zxing.dll'), (Join-Path $bin 'System.Drawing.Common.dll'))
$w = New-Object ZXing.Windows.Compatibility.BarcodeWriter
$w.Format = [Enum]::Parse($Fmt, 'CODE_128')
$o = New-Object ZXing.Common.EncodingOptions
$o.Width = 420; $o.Height = 140; $o.Margin = 10
$w.Options = $o
$w.Renderer = New-Object BareRenderer
$img = $w.Write('1112222')
$img.Save((Join-Path $out 'h_bare_renderer.png'), [System.Drawing.Imaging.ImageFormat]::Png)
Write-Host ("h) 自定义渲染器 -> {0}x{1}" -f $img.Width, $img.Height)
$img.Dispose()
