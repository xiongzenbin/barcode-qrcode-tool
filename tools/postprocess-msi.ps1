# MSI 后处理：把快捷方式从「播发式」改为标准快捷方式
#
# 背景：VS 安装包工程生成 MSI 时，Shortcut 表的 Target 列被写成功能名（如 DefaultFeature），
#       这属于"播发式快捷方式"。Windows 会在 %APPDATA%\Microsoft\Installer\{ProductCode}\
#       放一个通用图标的启动器 _XXXXXXXX.exe，导致桌面/开始菜单快捷方式显示的不是本程序图标。
# 处理：把 Target 改为主程序 exe 在 File 表中的键，成为直接指向真实 exe 的标准快捷方式，
#       图标即自动取自 exe 自身（应用图标）。同时刷新 PackageCode。
#
# 实现说明：Windows Installer 的 SQL 不支持 UPDATE，因此采用「读出 → DELETE → INSERT」的方式改写。
param(
    [Parameter(Mandatory = $true)][string]$Msi,
    [string]$ExeName = 'MyBarcodeTool.exe'
)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
if (-not (Test-Path $Msi)) { throw "找不到 MSI：$Msi" }

$installer = New-Object -ComObject WindowsInstaller.Installer
$db = $installer.GetType().InvokeMember('OpenDatabase', 'InvokeMethod', $null, $installer, @($Msi, 1))  # 1 = transacted

function New-View($sql) {
    $v = $db.GetType().InvokeMember('OpenView', 'InvokeMethod', $null, $db, @($sql))
    $v.GetType().InvokeMember('Execute', 'InvokeMethod', $null, $v, $null) | Out-Null
    return $v
}
function Read-All($sql) {
    $v = New-View $sql
    $rows = New-Object System.Collections.ArrayList
    while ($true) {
        $rec = $v.GetType().InvokeMember('Fetch', 'InvokeMethod', $null, $v, $null)
        if ($null -eq $rec) { break }
        $n = $rec.GetType().InvokeMember('FieldCount', 'GetProperty', $null, $rec, $null)
        $row = @()
        for ($i = 1; $i -le $n; $i++) { $row += [string]$rec.GetType().InvokeMember('StringData', 'GetProperty', $null, $rec, @($i)) }
        [void]$rows.Add($row)
    }
    $v.GetType().InvokeMember('Close', 'InvokeMethod', $null, $v, $null) | Out-Null
    return $rows
}
function Insert-Row($table, [string[]]$values) {
    $v = New-View "SELECT * FROM $table"
    $rec = $installer.GetType().InvokeMember('CreateRecord', 'InvokeMethod', $null, $installer, @($values.Count))
    for ($i = 0; $i -lt $values.Count; $i++) {
        $idx = $i + 1
        $val = [string]$values[$i]
        [void]$rec.GetType().InvokeMember('StringData', 'SetProperty', $null, $rec, @($idx, $val))
    }
    # msiViewModifyInsert = 1
    $v.GetType().InvokeMember('Modify', 'InvokeMethod', $null, $v, @(1, $rec)) | Out-Null
    $v.GetType().InvokeMember('Close', 'InvokeMethod', $null, $v, $null) | Out-Null
}

# ---- 1. 找到主程序 exe 及其所在目录 ----
# 非播发式快捷方式的 Target 必须是"可格式化路径"（Windows Installer 不做文件键解析），
# 因此这里拼成 [目录属性]文件名 的形式。
$exeKey = $null; $exeFileName = $null; $exeComponent = $null
foreach ($row in (Read-All 'SELECT File, FileName, Component_ FROM File')) {
    if ($row[1] -like "*$ExeName") {
        $exeKey = $row[0]
        $exeFileName = ($row[1] -split '\|')[-1]      # FileName 形如 "MYBARC~1.EXE|MyBarcodeTool.exe"
        $exeComponent = $row[2]
        break
    }
}
if (-not $exeKey) { throw "在 File 表中找不到 $ExeName" }
$exeDir = $null
foreach ($row in (Read-All 'SELECT Component, Directory_ FROM Component')) {
    if ($row[0] -eq $exeComponent) { $exeDir = $row[1]; break }
}
if (-not $exeDir) { throw "找不到 $exeKey 所在目录" }
$targetValue = '[' + $exeDir + ']' + $exeFileName
Write-Host ("  exe：{0}  目录：{1}  快捷方式目标：{2}" -f $exeKey, $exeDir, $targetValue)

# ---- 2. 读出 Shortcut 表 → 改写 Target / 清空 Icon_ → 重新写入 ----
# Shortcut 表列序：1 Shortcut, 2 Directory_, 3 Name, 4 Component_, 5 Target,
#                  6 Arguments, 7 Description, 8 Hotkey, 9 Icon_, 10 IconIndex, 11 ShowCmd, 12 WkDir
# Icon_ 留空时，Windows 会直接取 Target 所指向文件的图标 —— 即应用图标；
# 若保留 VS 生成的 Icon_，会指向安装缓存里的通用启动器图标（就是快捷方式显示不对的原因）。
$shortcuts = Read-All 'SELECT * FROM Shortcut'
$fixed = 0
foreach ($row in $shortcuts) {
    if ($row[4] -ne $targetValue) { $row[4] = $targetValue; $fixed++ }
    $row[8] = ''
}
$vDel = New-View 'DELETE FROM Shortcut'
$vDel.GetType().InvokeMember('Close', 'InvokeMethod', $null, $vDel, $null) | Out-Null
foreach ($row in $shortcuts) { Insert-Row 'Shortcut' $row }
Write-Host ("  已把 {0} 个快捷方式改为标准快捷方式（Target = 真实 exe，Icon_ 置空以使用 exe 自带图标）" -f $fixed)

# ---- 3. 刷新 PackageCode（包内容已变）----
$seed = 'BarcodeTool|PackageCode|' + (Get-Item $Msi).LastWriteTimeUtc.Ticks
$md5 = [System.Security.Cryptography.MD5]::Create()
$hash = $md5.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($seed))
$newPackageCode = '{' + (New-Object System.Guid -ArgumentList (,$hash)).ToString().ToUpperInvariant() + '}'
$props = Read-All 'SELECT * FROM Property'
$vDel2 = New-View 'DELETE FROM Property'
$vDel2.GetType().InvokeMember('Close', 'InvokeMethod', $null, $vDel2, $null) | Out-Null
foreach ($row in $props) {
    if ($row[0] -eq 'PackageCode') { $row[1] = $newPackageCode }
    Insert-Row 'Property' $row
}
Write-Host ("  PackageCode 已刷新：{0}" -f $newPackageCode)

$db.GetType().InvokeMember('Commit', 'InvokeMethod', $null, $db, $null) | Out-Null
Write-Host "  MSI 后处理完成"
