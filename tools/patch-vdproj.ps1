# 把安装包工程（vdproj）升级为「条码二维码工具 v2.0.0」。
# 支持 -Stage 1..4 分阶段应用，便于定位结构问题：
#   1 = 工程名/产品名/版本/厂商/ARP 信息
#   2 = 再剔除 GAC 框架程序集与重复依赖
#   3 = 再加入 图标 + 两份文档 文件条目与 Hierarchy
#   4 = 再加入 开始菜单文件夹 与 四个快捷方式（完整）
# 注意：vdproj 必须保存为「带 BOM 的 UTF-8」，否则 VS 会按 CodePage 936 读取中文导致工程加载失败。
param(
    [int]$Stage = 5,
    [string]$Source,
    [string]$Target
)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$Root = Split-Path -Parent $PSScriptRoot
$backup = Join-Path $PSScriptRoot 'vdproj.backup'
$vdproj = Join-Path $Root '安装包\条码二维码工具.vdproj'
if (-not $Source) { $Source = $backup }
if (-not $Target) { $Target = $vdproj }

$utf8 = New-Object System.Text.UTF8Encoding($false)
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$text = [System.IO.File]::ReadAllText($Source, $utf8)
$NL = "`r`n"

function Replace-Once([string]$src, [string]$find, [string]$repl, [string]$what) {
    $i = $src.IndexOf($find)
    if ($i -lt 0) { throw "未找到待替换内容：$what" }
    return $src.Substring(0, $i) + $repl + $src.Substring($i + $find.Length)
}
function Change([string]$find, [string]$repl, [string]$what) { $script:text = Replace-Once $script:text $find $repl $what }

$KICON  = '_A1B2C3D4E5F60718293A4B5C6D7EF001'
$KUSAGE = '_A1B2C3D4E5F60718293A4B5C6D7EF002'
$KDISC  = '_A1B2C3D4E5F60718293A4B5C6D7EF003'
$KMENU  = '_A1B2C3D4E5F60718293A4B5C6D7EF004'
$KSAPP  = '_A1B2C3D4E5F60718293A4B5C6D7EF005'
$KSMNU  = '_A1B2C3D4E5F60718293A4B5C6D7EF006'
$KSUSE  = '_A1B2C3D4E5F60718293A4B5C6D7EF007'
$KSDIS  = '_A1B2C3D4E5F60718293A4B5C6D7EF008'
$KEXE    = '_A1B2C3D4E5F60718293A4B5C6D7EF010'   # 主程序 exe
$KCFG    = '_A1B2C3D4E5F60718293A4B5C6D7EF011'   # MyBarcodeTool.exe.config
$KZXING  = '_A1B2C3D4E5F60718293A4B5C6D7EF012'   # zxing.dll
$KPRES   = '_A1B2C3D4E5F60718293A4B5C6D7EF013'   # zxing.presentation.dll
$KCOMPAT = '_A1B2C3D4E5F60718293A4B5C6D7EF014'   # ZXing.Windows.Compatibility.dll
$KDRAW   = '_A1B2C3D4E5F60718293A4B5C6D7EF015'   # System.Drawing.Common.dll

$FILEGUID = '{1FB2D0AE-D3B9-43D4-B9DD-F88EC61E35DE}'
$SHRTGUID = '{970C0BB2-C7D0-45D7-ABFA-7EC378858BC0}'
$SUBFOLD  = '{9EF0B969-E518-4E46-987F-47570745A589}'

$TARGETDIR  = '_21742B43BDDA484AA067CB9B2B888236'
$PROGMENU   = '_0BC3BA3DB71345BBBD23FF184A505C46'
$DESKTOP    = '_1B9F764416FF4D8FA48F1B91231C8DF2'
$PROJOUTPUT = '_91613A8FE5A746B2BE0F114EB57B8F36'

# ---------- 版本号（从 AppInfo.vb 读取，ProductCode/PackageCode 按版本派生）----------
$appInfoPath = Join-Path $Root 'MyBarcodeTool\AppInfo.vb'
$appInfoText = [System.IO.File]::ReadAllText($appInfoPath, $utf8)
if ($appInfoText -notmatch 'AppVersion As String = "([^"]+)"') { throw '无法从 AppInfo.vb 读取版本号' }
$AppVersion = $Matches[1]
$md5 = [System.Security.Cryptography.MD5]::Create()
function New-DeterministicGuid([string]$seed) {
    $hash = $md5.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($seed))
    return '{' + (New-Object System.Guid -ArgumentList (,$hash)).ToString().ToUpperInvariant() + '}'
}
$ProductCode = New-DeterministicGuid ('BarcodeTool|ProductCode|' + $AppVersion)
$PackageCode = New-DeterministicGuid ('BarcodeTool|PackageCode|' + $AppVersion)
Write-Host ("  版本号：{0}  ProductCode：{1}" -f $AppVersion, $ProductCode)

# ---------- Stage 1：工程名 / 产品名 / 版本 / 厂商 ----------
Change '"ProjectName" = "8:条码二维码解释器"' '"ProjectName" = "8:条码二维码工具"' 'ProjectName'
Change '"OutputFilename" = "8:Debug\\条码二维码解释器.msi"' '"OutputFilename" = "8:Debug\\条码二维码工具.msi"' 'Debug 输出名'
Change '"OutputFilename" = "8:Release\\条码二维码解释器.msi"' '"OutputFilename" = "8:Release\\条码二维码工具.msi"' 'Release 输出名'
Change '"ProductName" = "8:条码二维码解释器"' '"ProductName" = "8:条码二维码工具"' 'ProductName'
Change '"ProductCode" = "8:{468D032B-D5AE-4ABD-BAC8-1971C9A145B2}"' ('"ProductCode" = "8:' + $ProductCode + '"') 'ProductCode'
Change '"PackageCode" = "8:{DDAC0A6C-65F8-46EB-8FE0-8B2464841C06}"' ('"PackageCode" = "8:' + $PackageCode + '"') 'PackageCode'
Change '"RemovePreviousVersions" = "11:FALSE"' '"RemovePreviousVersions" = "11:TRUE"' 'RemovePreviousVersions'
Change '"ProductVersion" = "8:1.0.0"' ('"ProductVersion" = "8:' + $AppVersion + '"') 'ProductVersion'
Change '"Manufacturer" = "8:Default Company Name"' '"Manufacturer" = "8:熊正斌"' 'Manufacturer'
Change '"Title" = "8:条码二维码解释器"' '"Title" = "8:条码二维码工具"' 'Title'
Change '"ARPHELPLINK" = "8:"' '"ARPHELPLINK" = "8:mailto:18970091560@189.cn"' 'ARPHELPLINK'
Change '"ARPCONTACT" = "8:Default Company Name"' '"ARPCONTACT" = "8:熊正斌 <18970091560@189.cn>"' 'ARPCONTACT'
Change '"ARPCOMMENTS" = "8:"' '"ARPCOMMENTS" = "8:条码/二维码生成与识别免费工具。本软件按「现状」提供，不作任何担保；请自行验证生成结果并在正式使用前实际扫码测试；因使用本软件造成的任何损失，开发者不承担责任。全程本机离线运行，不联网、不上传、不收集任何数据。"' 'ARPCOMMENTS'
Change '"ARPURLINFOABOUT" = "8:"' '"ARPURLINFOABOUT" = "8:"' 'ARPURLINFOABOUT'
Change '"ARPPRODUCTICON" = "8:"' '"ARPPRODUCTICON" = "8:"' 'ARPPRODUCTICON（快捷方式统一用应用图标，见下）'

# 纯用户级安装：装到 %LOCALAPPDATA%\Programs，且不写 HKLM（否则非管理员用户安装会失败，错误码 1603）
Change '"DefaultLocation" = "8:[ProgramFilesFolder][Manufacturer]\\[ProductName]"' '"DefaultLocation" = "8:[LocalAppDataFolder]Programs\\[ProductName]"' 'TARGETDIR 安装位置'
$hklmIdx = $text.IndexOf('            "HKLM"' + $NL)
$hkcuIdx = $text.IndexOf('            "HKCU"' + $NL)
if ($hklmIdx -lt 0 -or $hkcuIdx -lt 0 -or $hkcuIdx -le $hklmIdx) { throw '未找到 Registry 的 HKLM/HKCU 段' }
$hklmEmpty = '            "HKLM"' + $NL + '            {' + $NL + '                "Keys"' + $NL + '                {' + $NL + '                }' + $NL + '            }' + $NL
$text = $text.Substring(0, $hklmIdx) + $hklmEmpty + $text.Substring($hkcuIdx)

if ($Stage -ge 2) {
    # ---------- Stage 2：把 GAC 框架程序集与重复依赖标记为 Exclude（VS 会重新检测依赖，只能标记排除） ----------
    $dropKeys = @(
        '_4CF25FE33872D2016D7BFF984D3C24DD',   # System.Net.Http (GAC)
        '_63D318D641B8C94B647D58D83F0A7103',   # System.Diagnostics.Tracing (GAC)
        '_AF706C1A7C75EAC5D3331AD52AEB6C41',   # System.IO.Compression.FileSystem (GAC)
        '_CDD670285876A91F15463BE1A8D4DD63',   # System.IO.Compression (GAC)
        '_E244A4947AFC873492011E7FB9660580',   # netstandard.dll（.NET 4.7.2 已在 GAC 提供）
        '_FC6FA5F6D34C29FABE5B0A327587712C'    # System.Net.Http（重复项）
    )
    foreach ($k in $dropKeys) {
        $rx = New-Object System.Text.RegularExpressions.Regex(
            '"\{9F6F8455-1EF1-4B85-886A-4223BCC8E7F7\}:' + [regex]::Escape($k) + '"\r\n            \{[\s\S]*?\r\n            \}\r\n')
        $m = $rx.Match($text)
        if (-not $m.Success) { throw "未找到依赖文件条目：$k" }
        $entry = $m.Value
        $idx = $entry.LastIndexOf('"Exclude" = "11:FALSE"')
        if ($idx -lt 0) { throw "依赖条目缺少 Exclude 字段：$k" }
        $entry = $entry.Substring(0, $idx) + '"Exclude" = "11:TRUE"' + $entry.Substring($idx + '"Exclude" = "11:FALSE"'.Length)
        $text = $text.Remove($m.Index, $m.Length).Insert($m.Index, $entry)
    }
}

function New-FileEntry([string]$key, [string]$sourcePath, [string]$targetName) {
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.Append('            "' + $FILEGUID + ':' + $key + '"').Append($NL)
    [void]$sb.Append('            {').Append($NL)
    [void]$sb.Append('            "SourcePath" = "8:' + $sourcePath + '"').Append($NL)
    [void]$sb.Append('            "TargetName" = "8:' + $targetName + '"').Append($NL)
    [void]$sb.Append('            "Tag" = "8:"').Append($NL)
    [void]$sb.Append('            "Folder" = "8:' + $TARGETDIR + '"').Append($NL)
    [void]$sb.Append('            "Condition" = "8:"').Append($NL)
    [void]$sb.Append('            "Transitive" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "Vital" = "11:TRUE"').Append($NL)
    [void]$sb.Append('            "ReadOnly" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "Hidden" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "System" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "Permanent" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "SharedLegacy" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "PackageAs" = "3:1"').Append($NL)
    [void]$sb.Append('            "Register" = "3:1"').Append($NL)
    [void]$sb.Append('            "Exclude" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "IsDependency" = "11:FALSE"').Append($NL)
    [void]$sb.Append('            "IsolateTo" = "8:"').Append($NL)
    [void]$sb.Append('            }').Append($NL)
    return $sb.ToString()
}

if ($Stage -ge 3) {
    # ---------- Stage 3：图标 + 两份文档 ----------
    $newFiles = (New-FileEntry $KICON  '..\\MyBarcodeTool\\app.ico' 'app.ico') +
                (New-FileEntry $KUSAGE '使用说明.txt' '使用说明.txt') +
                (New-FileEntry $KDISC  '免责声明.txt' '免责声明.txt')
    $ftIdx = $text.IndexOf('        "FileType"')
    if ($ftIdx -lt 0) { throw '未找到 FileType 小节' }
    $fileClose = $text.LastIndexOf('        }' + $NL, $ftIdx)
    if ($fileClose -lt 0) { throw '未找到 File 小节结束位置' }
    $text = $text.Insert($fileClose, $newFiles)

    $hierIdx = $text.IndexOf('    "Configurations"')
    if ($hierIdx -lt 0) { throw '未找到 Configurations 小节' }
    $hierClose = $text.LastIndexOf('    }' + $NL, $hierIdx)
    if ($hierClose -lt 0) { throw '未找到 Hierarchy 结束位置' }
    $hier = ''
    foreach ($k in @($KICON, $KUSAGE, $KDISC)) {
        $hier += '        "Entry"' + $NL + '        {' + $NL +
                 '        "MsmKey" = "8:' + $k + '"' + $NL +
                 '        "OwnerKey" = "8:_UNDEFINED"' + $NL +
                 '        "MsmSig" = "8:_UNDEFINED"' + $NL +
                 '        }' + $NL
    }
    $text = $text.Insert($hierClose, $hier)
}

if ($Stage -ge 4) {
    # ---------- Stage 4：开始菜单文件夹 + 四个快捷方式 ----------
    $progMenuFind = '            "Property" = "8:ProgramMenuFolder"' + $NL + '                "Folders"' + $NL + '                {' + $NL + '                }'
    $progMenuRepl = '            "Property" = "8:ProgramMenuFolder"' + $NL + '                "Folders"' + $NL + '                {' + $NL +
                    '                    "' + $SUBFOLD + ':' + $KMENU + '"' + $NL +
                    '                    {' + $NL +
                    '                    "Name" = "8:条码二维码工具"' + $NL +
                    '                    "AlwaysCreate" = "11:FALSE"' + $NL +
                    '                    "Condition" = "8:"' + $NL +
                    '                    "Transitive" = "11:FALSE"' + $NL +
                    '                        "Folders"' + $NL +
                    '                        {' + $NL +
                    '                        }' + $NL +
                    '                    }' + $NL +
                    '                }'
    Change $progMenuFind $progMenuRepl '开始菜单文件夹'

    function New-Shortcut([string]$key, [string]$name, [string]$desc, [string]$target, [string]$folder, [string]$arguments = '') {
        $sb = New-Object System.Text.StringBuilder
        [void]$sb.Append('            "' + $SHRTGUID + ':' + $key + '"').Append($NL)
        [void]$sb.Append('            {').Append($NL)
        [void]$sb.Append('            "Name" = "8:' + $name + '"').Append($NL)
        [void]$sb.Append('            "Arguments" = "8:' + $arguments + '"').Append($NL)
        [void]$sb.Append('            "Description" = "8:' + $desc + '"').Append($NL)
        [void]$sb.Append('            "ShowCmd" = "3:1"').Append($NL)
        [void]$sb.Append('            "IconIndex" = "3:0"').Append($NL)
        [void]$sb.Append('            "Transitive" = "11:FALSE"').Append($NL)
        [void]$sb.Append('            "Target" = "8:' + $target + '"').Append($NL)
        [void]$sb.Append('            "Folder" = "8:' + $folder + '"').Append($NL)
        [void]$sb.Append('            "WorkingFolder" = "8:' + $TARGETDIR + '"').Append($NL)
        [void]$sb.Append('            "Icon" = "8:"').Append($NL)
        [void]$sb.Append('            "Feature" = "8:"').Append($NL)
        [void]$sb.Append('            }').Append($NL)
        return $sb.ToString()
    }

    $oldShortcut = '            "' + $SHRTGUID + ':_EA3C2155BD6D4DF0BCBF876153C9A980"' + $NL +
                   '            {' + $NL +
                   '            "Name" = "8:条码二维码解释器"' + $NL +
                   '            "Arguments" = "8:"' + $NL +
                   '            "Description" = "8:"' + $NL +
                   '            "ShowCmd" = "3:1"' + $NL +
                   '            "IconIndex" = "3:0"' + $NL +
                   '            "Transitive" = "11:FALSE"' + $NL +
                   '            "Target" = "8:' + $PROJOUTPUT + '"' + $NL +
                   '            "Folder" = "8:' + $DESKTOP + '"' + $NL +
                   '            "WorkingFolder" = "8:' + $TARGETDIR + '"' + $NL +
                   '            "Icon" = "8:"' + $NL +
                   '            "Feature" = "8:"' + $NL +
                   '            }' + $NL

    # 快捷方式只有两个：桌面 + 开始菜单，目标都指向主程序 exe。
    # Stage 5 起指向显式文件条目（标准快捷方式），否则指向项目输出（会被 Windows 变成"播发式快捷方式"，显示通用图标）。
    # 说明：不再为「使用说明 / 免责声明」单独建立开始菜单快捷方式（按用户要求）；
    #       两份文档仍随程序安装到程序目录，程序内「帮助」菜单也可随时查看。
    $shortcutTarget = $PROJOUTPUT
    if ($Stage -ge 5) { $shortcutTarget = $KEXE }
    $newShortcuts = (New-Shortcut $KSAPP '条码二维码工具' '条码 / 二维码生成与识别工具' $shortcutTarget $DESKTOP) +
                    (New-Shortcut $KSMNU '条码二维码工具' '条码 / 二维码生成与识别工具' $shortcutTarget $KMENU)
    Change $oldShortcut $newShortcuts '快捷方式'
}

if ($Stage -ge 5) {
    # ---------- Stage 5：用显式文件条目取代「项目输出」 ----------
    # 原因：VS 安装包工程把指向「项目输出」的快捷方式做成"播发式快捷方式"，
    #       Windows 会在 %APPDATA%\Microsoft\Installer\ 放一个通用图标的启动器，
    #       导致桌面/开始菜单快捷方式显示的不是本程序图标。
    #       改为普通文件条目后，快捷方式的目标就是真实 exe，图标自然正确；
    #       同时也不再触发框架程序集依赖的重复打包告警。

    # 1) 删除「项目输出」小节
    $poRx = New-Object System.Text.RegularExpressions.Regex('        "ProjectOutput"\r\n        \{\r\n[\s\S]*?\r\n        \}\r\n')
    if (-not $poRx.IsMatch($text)) { throw '未找到 ProjectOutput 小节' }
    $text = $poRx.Replace($text, '', 1)

    # 2) 删除所有依赖文件条目，并记录它们的键，用于清理 Hierarchy
    $depRx = New-Object System.Text.RegularExpressions.Regex(
        '            "\{9F6F8455-1EF1-4B85-886A-4223BCC8E7F7\}:(_[0-9A-Fa-f]{32})"\r\n            \{[\s\S]*?\r\n            \}\r\n')
    $depKeys = @()
    foreach ($m in $depRx.Matches($text)) { $depKeys += $m.Groups[1].Value }
    $text = $depRx.Replace($text, '')

    # 3) 清理 Hierarchy 中与项目输出、被删依赖相关的记录
    $dropRefs = @($PROJOUTPUT) + $depKeys
    $n = 0
    foreach ($k in $dropRefs) {
        $hierRx = New-Object System.Text.RegularExpressions.Regex(
            '        "Entry"\r\n        \{\r\n        "(?:MsmKey|OwnerKey)" = "8:' + [regex]::Escape($k) + '"\r\n(?:        "[^"]+" = "8:[^"]*"\r\n){2}        \}\r\n')
        while ($hierRx.IsMatch($text)) { $text = $hierRx.Replace($text, '', 1); $n++ }
    }
    Write-Host ("  已移除 项目输出 + {0} 个依赖条目，清理 Hierarchy 记录 {1} 条" -f $depKeys.Count, $n)

    # 4) 显式加入运行所需文件（与 bin\Release 一致，已实测 6 个文件即可运行）
    $runtimeFiles = @(
        @($KEXE,    '..\\MyBarcodeTool\\bin\\Release\\MyBarcodeTool.exe',                     'MyBarcodeTool.exe'),
        @($KCFG,    '..\\MyBarcodeTool\\bin\\Release\\MyBarcodeTool.exe.config',              'MyBarcodeTool.exe.config'),
        @($KZXING,  '..\\MyBarcodeTool\\bin\\Release\\zxing.dll',                             'zxing.dll'),
        @($KPRES,   '..\\MyBarcodeTool\\bin\\Release\\zxing.presentation.dll',                'zxing.presentation.dll'),
        @($KCOMPAT, '..\\MyBarcodeTool\\bin\\Release\\ZXing.Windows.Compatibility.dll',       'ZXing.Windows.Compatibility.dll'),
        @($KDRAW,   '..\\MyBarcodeTool\\bin\\Release\\System.Drawing.Common.dll',             'System.Drawing.Common.dll')
    )
    $runtimeEntries = ''
    foreach ($rf in $runtimeFiles) { $runtimeEntries += (New-FileEntry $rf[0] $rf[1] $rf[2]) }

    $ftIdx2 = $text.IndexOf('        "FileType"')
    if ($ftIdx2 -lt 0) { throw '未找到 FileType 小节' }
    $fileClose2 = $text.LastIndexOf('        }' + $NL, $ftIdx2)
    if ($fileClose2 -lt 0) { throw '未找到 File 小节结束位置' }
    $text = $text.Insert($fileClose2, $runtimeEntries)

    # 5) Hierarchy 登记新文件
    $hierIdx2 = $text.IndexOf('    "Configurations"')
    $hierClose2 = $text.LastIndexOf('    }' + $NL, $hierIdx2)
    $hier2 = ''
    foreach ($rf in $runtimeFiles) {
        $hier2 += '        "Entry"' + $NL + '        {' + $NL +
                  '        "MsmKey" = "8:' + $rf[0] + '"' + $NL +
                  '        "OwnerKey" = "8:_UNDEFINED"' + $NL +
                  '        "MsmSig" = "8:_UNDEFINED"' + $NL +
                  '        }' + $NL
    }
    $text = $text.Insert($hierClose2, $hier2)
}

[System.IO.File]::WriteAllText($Target, $text, $utf8Bom)
$open = ([regex]::Matches($text, '\{')).Count
$close = ([regex]::Matches($text, '\}')).Count
Write-Host ("Stage {0} 已应用 -> {1}（花括号 左={2} 右={3}）" -f $Stage, $Target, $open, $close)
