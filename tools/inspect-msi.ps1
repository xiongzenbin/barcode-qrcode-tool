# 检查生成的 MSI：产品信息、文件、快捷方式、图标
param(
    [string]$Msi
)
$Root = Split-Path -Parent $PSScriptRoot
if (-not $Msi) { $Msi = Join-Path $Root '安装包\Release\条码二维码工具.msi' }
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$installer = New-Object -ComObject WindowsInstaller.Installer
$db = $installer.GetType().InvokeMember('OpenDatabase', 'InvokeMethod', $null, $installer, @($Msi, 0))

function Query([string]$sql) {
    $view = $db.GetType().InvokeMember('OpenView', 'InvokeMethod', $null, $db, @($sql))
    $view.GetType().InvokeMember('Execute', 'InvokeMethod', $null, $view, $null) | Out-Null
    $rows = @()
    while ($true) {
        $rec = $view.GetType().InvokeMember('Fetch', 'InvokeMethod', $null, $view, $null)
        if ($null -eq $rec) { break }
        $count = $rec.GetType().InvokeMember('FieldCount', 'GetProperty', $null, $rec, $null)
        $row = @()
        for ($i = 1; $i -le $count; $i++) {
            $row += [string]$rec.GetType().InvokeMember('StringData', 'GetProperty', $null, $rec, @($i))
        }
        $rows += , $row
    }
    $view.GetType().InvokeMember('Close', 'InvokeMethod', $null, $view, $null) | Out-Null
    return $rows
}

Write-Host ("MSI：{0}（{1:N0} 字节）" -f $Msi, (Get-Item $Msi).Length)
Write-Host ""
Write-Host "=== 产品信息（Property 表）==="
foreach ($r in (Query "SELECT Property, Value FROM Property") | Where-Object { $_[0] -in @('ProductName','ProductVersion','Manufacturer','ARPCONTACT','ARPCOMMENTS','ARPPRODUCTICON','ARPHELPLINK','ProductCode','UpgradeCode') }) {
    $v = $r[1]
    if ($v.Length -gt 90) { $v = $v.Substring(0, 90) + '…' }
    Write-Host ("  {0,-18} = {1}" -f $r[0], $v)
}

Write-Host ""
Write-Host "=== 快捷方式（Shortcut 表）==="
foreach ($r in (Query "SELECT Shortcut, Directory_, Name, Target, Icon_ FROM Shortcut")) {
    Write-Host ("  [{0}] {1}  -> 目标 {2}" -f $r[1], $r[2], $r[3])
}

Write-Host ""
Write-Host "=== 随包文档与图标（File 表）==="
Write-Host "=== 安装的文件 ==="
foreach ($r in (Query "SELECT FileName, FileSize FROM File")) {
    Write-Host ("  {0}  ({1} 字节)" -f $r[0], $r[1])
}

Write-Host ""
Write-Host ("=== 统计：File 表 {0} 项，Shortcut 表 {1} 项，Icon 表 {2} 项 ===" -f `
    (Query "SELECT File FROM File").Count, (Query "SELECT Shortcut FROM Shortcut").Count, (Query "SELECT Name FROM Icon").Count)
