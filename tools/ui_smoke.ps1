param(
    [string]$Exe,
    [string]$OutDir
)
$Root = Split-Path -Parent $PSScriptRoot
if (-not $Exe) { $Exe = Join-Path $Root 'MyBarcodeTool\bin\Release\MyBarcodeTool.exe' }
if (-not $OutDir) { $OutDir = Join-Path $Root 'dist\_verify\ui' }

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms

Add-Type @'
using System;
using System.Runtime.InteropServices;
using System.Text;
public class W32 {
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowTextW(IntPtr hWnd, StringBuilder text, int count);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr hWnd, IntPtr hdc, uint flags);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
}
'@

function Get-Windows([int]$processId) {
    $result = New-Object System.Collections.ArrayList
    $cb = [W32+EnumWindowsProc]{
        param($hWnd, $lParam)
        $p = 0
        [void][W32]::GetWindowThreadProcessId($hWnd, [ref]$p)
        if ($p -eq $processId) {
            $sb = New-Object System.Text.StringBuilder 512
            [void][W32]::GetWindowTextW($hWnd, $sb, 512)
            $r = New-Object W32+RECT
            [void][W32]::GetWindowRect($hWnd, [ref]$r)
            [void]$result.Add([pscustomobject]@{
                Handle = $hWnd; Title = $sb.ToString(); Visible = [W32]::IsWindowVisible($hWnd)
                Width = $r.Right - $r.Left; Height = $r.Bottom - $r.Top; X = $r.Left; Y = $r.Top
            })
        }
        return $true
    }
    [void][W32]::EnumWindows($cb, [IntPtr]::Zero)
    return $result
}

function Save-Shot($hWnd, $file, $w, $h) {
    if ($w -le 0 -or $h -le 0) { return $false }
    $bmp = New-Object System.Drawing.Bitmap($w, $h)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $hdc = $g.GetHdc()
    $ok = [W32]::PrintWindow($hWnd, $hdc, 2)
    $g.ReleaseHdc($hdc); $g.Dispose()
    if ($ok) { $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png) }
    $bmp.Dispose()
    return $ok
}

function Capture-Window($procId, $name, $titleLike) {
    $wins = Get-Windows $procId | Where-Object { $_.Visible -and $_.Width -gt 200 -and $_.Title -ne '' }
    $target = $null
    if ($titleLike) { $target = $wins | Where-Object { $_.Title -like $titleLike } | Select-Object -First 1 }
    if (-not $target) { $target = $wins | Sort-Object { $_.Width * $_.Height } -Descending | Select-Object -First 1 }
    if (-not $target) { Write-Host "  [$name] 找不到窗口" -ForegroundColor Yellow; return }
    [void][W32]::SetForegroundWindow($target.Handle)
    Start-Sleep -Milliseconds 700
    $file = Join-Path $OutDir "$name.png"
    $ok = Save-Shot $target.Handle $file $target.Width $target.Height
    $mark = if ($ok) { 'OK  ' } else { '失败' }
    Write-Host ("  [{0}] {1} {2,4}x{3,-4} {4}" -f $name, $mark, $target.Width, $target.Height, $target.Title)
}

New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
Write-Host "启动：$Exe"
$proc = Start-Process -FilePath $Exe -PassThru
Start-Sleep -Seconds 7
if ($proc.HasExited) { Write-Host "进程已退出，退出码 $($proc.ExitCode)" -ForegroundColor Red; exit 2 }

$main = Get-Windows $proc.Id | Where-Object { $_.Visible -and $_.Width -gt 400 } | Sort-Object { $_.Width * $_.Height } -Descending | Select-Object -First 1
if ($main) { [void][W32]::SetForegroundWindow($main.Handle); Start-Sleep -Milliseconds 600 }

Capture-Window $proc.Id 'ui_1_generate' '条码二维码工具*'
[System.Windows.Forms.SendKeys]::SendWait('^{TAB}'); Start-Sleep -Milliseconds 900
Capture-Window $proc.Id 'ui_2_decode' '条码二维码工具*'
[System.Windows.Forms.SendKeys]::SendWait('^{TAB}'); Start-Sleep -Milliseconds 900
Capture-Window $proc.Id 'ui_3_batch' '条码二维码工具*'

[System.Windows.Forms.SendKeys]::SendWait('{F1}'); Start-Sleep -Seconds 1
Capture-Window $proc.Id 'ui_4_usage' '使用说明*'
[System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep -Milliseconds 800

Capture-Window $proc.Id 'ui_5_back' '条码二维码工具*'
[System.Windows.Forms.SendKeys]::SendWait('%h'); Start-Sleep -Milliseconds 600
[System.Windows.Forms.SendKeys]::SendWait('a'); Start-Sleep -Seconds 1
Capture-Window $proc.Id 'ui_6_about' '关于*'
[System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep -Milliseconds 800

[System.Windows.Forms.SendKeys]::SendWait('%h'); Start-Sleep -Milliseconds 600
[System.Windows.Forms.SendKeys]::SendWait('d'); Start-Sleep -Seconds 1
Capture-Window $proc.Id 'ui_7_disclaimer' '免责声明*'

Stop-Process -Id $proc.Id -Force
Write-Host "已关闭进程 $($proc.Id)"
