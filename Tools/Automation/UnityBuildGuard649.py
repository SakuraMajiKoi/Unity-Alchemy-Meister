"""Read-only launch admission and fail-closed output classification; no activation."""
import json,shutil,subprocess

def classify(exit_code, log, marker_ok, outputs_ok, pins_ok, timed_out=False):
    if not pins_ok:return 'FAIL_PIN_CHANGED'
    if timed_out:return 'FAIL_TIMEOUT'
    if exit_code==198 or 'No valid Unity Editor license found' in log:
        return 'BLOCKED_LICENSE_CONTEXT'
    if exit_code!=0:return 'FAIL_EDITOR'
    if not marker_ok:return 'FAIL_BUILD_MARKER'
    if not outputs_ok:return 'FAIL_OUTPUT'
    return 'PASS'

def preflight(run=subprocess.run, which=shutil.which):
    # The649 investigation witnessed this query denied only in the restricted
    # context. It is a context diagnostic, never proof of license entitlement.
    shell=which('pwsh')
    if not shell:return dict(status='BLOCKED_CONTEXT',reason='PowerShell context diagnostic unavailable')
    command=[shell,'-NoProfile','-NonInteractive','-Command',
        "$ErrorActionPreference='Stop'; $null=Get-CimInstance Win32_OperatingSystem -Property Caption; Write-Output 'UNITY_WMI_CONTEXT_OK'"]
    result=run(command,capture_output=True,timeout=20)
    if result.returncode!=0 or b'UNITY_WMI_CONTEXT_OK' not in result.stdout:
        return dict(status='BLOCKED_CONTEXT',reason='Read-only WMI context check denied; obtain approved normal-user execution, do not infer missing license',exit=result.returncode)
    cli=which('unity')
    if not cli:return dict(status='BLOCKED_LICENSE_CHECK',reason='Supported Unity CLI unavailable; no automatic activation or blind editor launch')
    result=run([cli,'license','status','--format','json'],capture_output=True,timeout=30)
    try:
        packet=json.loads(result.stdout.decode('utf-8-sig'));data=packet['data']
        if not isinstance(packet,dict) or not isinstance(data,dict):raise TypeError('License result must be objects')
    except (ValueError,KeyError,TypeError):return dict(status='BLOCKED_LICENSE_CHECK',reason='Invalid Unity license-status result',exit=result.returncode)
    # Never copy account, machine ID, serial, organization or auth material into
    # build manifests. Neither sign-in nor code-signature warnings imply expiry.
    active=data.get('active') is True
    ok=result.returncode==0 and packet.get('success') is True and active
    return dict(status='READY' if ok else 'BLOCKED_LICENSE_CONTEXT',wmiAvailable=True,active=active,
        signedIn=data.get('signedIn') is True,exit=result.returncode,
        reason='Read-only CLI reports active license; Editor must still independently admit build' if ok else 'License unavailable in this execution context; no activation or retry performed')
