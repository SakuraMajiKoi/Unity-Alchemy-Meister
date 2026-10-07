param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$native = Join-Path $workspace 'Tools\Artifacts\EushullyRoom'
$imports = Get-Content -LiteralPath (Join-Path $native 'native-save-path-imports.txt') -Raw
$pathHelper = Get-Content -LiteralPath (Join-Path $native 'native-save-path-caller-40b680.txt') -Raw
$loadHandler = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\SrpgBoundary\native-loader-caller-428a70.txt') -Raw
$literals = Get-Content -LiteralPath (Join-Path $native 'native-path-config-literals.txt') -Raw
$settings = Get-Content -LiteralPath (Join-Path $native 'native-settings-object-471270.txt') -Raw
$registryLoad = Get-Content -LiteralPath (Join-Path $native 'native-savepath-settings-472530.txt') -Raw

if ($imports -notmatch '(?s)IMPORT SHGetSpecialFolderPathA.*?REF 0040b76b caller=0040b680' -or
    $pathHelper -notmatch '(?s)0040b75f  PUSH 0x1.*?0040b761  PUSH 0x1a.*?0040b76b  CALL dword ptr \[0x005742a4\]' -or
    $pathHelper -notmatch '(?s)0040b778  CALL dword ptr \[0x005740cc\].*?0040b78a  CALL dword ptr \[0x005740c8\].*?0040b79d  PUSH 0x801c.*?0040b7a3  CALL EAX' -or
    $pathHelper -notmatch '(?s)0040b835  MOV ECX,0x5756b4.*?0040b867  JZ 0x0040b87d.*?0040b871  PUSH 0x57450c.*?0040b885  LEA EDX,\[EBP \+ 0xfffffdf0\].*?0040b894  PUSH 0x575b8c.*?0040b8a5  CALL 0x00407ab0' -or
    $literals -notmatch '(?s)00575ba8=set:UseAppDataFolder.*?00575b98=set:SavePath' -or
    $literals -notmatch '(?s)005756b4=\r?\n.*?0057450c=\\\r?\n00575b8c=%s\\SAVE.DAT\r?\n0057f188=SAVE' -or
    $settings -notmatch '(?s)local_11c\[1\] = 0;\s*FUN_0042dd80\(s_set_UseAppDataFolder_00575ba8,local_11c \+ 1\).*?FUN_0040aa90\(&DAT_0057f188,4\).*?FUN_0042de80\(s_set_SavePath_00575b98,local_154\)' -or
    $registryLoad -notmatch '(?s)RegQueryValueExA\(local_240,s_SavePath_0057f2f4.*?FUN_0042dd80\(s_set_UseAppDataFolder_00575ba8,&local_218\)' -or
    $loadHandler -notmatch '(?s)00428ab9  CALL 0x0040b680.*?00428acb  LEA ECX,\[EBP \+ 0xfffffdfc\].*?FUN_0040faa0' -or
    -not (Test-Path -LiteralPath (Join-Path $workspace 'Tools\Automation\Check-NativeShellAppDataRoot.py'))) {
    throw 'Native save-path resolution or isolated-root gate changed.'
}

'PASS native_load_path=SHGetFolderPathA/CSIDL_LOCAL_APPDATA_on_modern_OS default_relative_root=SAVE registry_SavePath_sets_appdata isolated_root_gate=available'
