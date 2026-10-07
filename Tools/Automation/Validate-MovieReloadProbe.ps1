param([string]$NativeDirectory='Tools/Artifacts/CombatC2f4e7/Verified/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4e7/Verified/Reload',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
$sourceHash='426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'
if((Get-FileHash -LiteralPath $media).Hash -ne $sourceHash){throw 'Approved ordinary movie bytes differ; launch forbidden'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@()
foreach($architecture in @('x86','x64')) {
    foreach($repeat in 0..1) {
        $directory=Join-Path $output "$architecture-$repeat"
        New-Item -ItemType Directory -Force $directory|Out-Null
        $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
        $info=[Diagnostics.ProcessStartInfo]::new($exe)
        $info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        foreach($argument in @($media,'--reload')){$info.ArgumentList.Add($argument)}
        $owned=[Diagnostics.Process]::Start($info)
        $stdout=$owned.StandardOutput.ReadToEndAsync();$stderr=$owned.StandardError.ReadToEndAsync()
        if(-not $owned.WaitForExit(60000)){$owned.Kill($true);throw 'Owned reload probe timeout'}
        [IO.File]::WriteAllText((Join-Path $directory 'trace.json'),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $directory 'stderr.log'),$stderr.Result)
        if($owned.ExitCode -ne 0){throw "Reload probe failed: $architecture/$repeat"}
        $trace=$stdout.Result|ConvertFrom-Json
        if($trace.scope -ne 'public-DirectShow:numeric-only:muted:no-buffer-reads:not-original-loader' -or $trace.scenarios.Count -ne 4){throw 'Reload scope/scenario set differs'}
        foreach($case in $trace.scenarios) {
            if($case.firstLoad.addRenderer -lt 0 -or $case.firstLoad.addSource -lt 0 -or $case.firstLoad.render -lt 0){throw 'Initial load failed'}
            if($case.verifiedMutedRenderersBefore -lt 1 -or $case.verifiedMutedRenderersAfter -lt 1){throw 'Audio mute missing'}
            if(-not $case.before.positionIdentityRetained -or -not $case.after.positionIdentityRetained -or -not $case.after.firstSinkRetained -or -not $case.after.firstSourceRetained){throw 'Existing interfaces/filters unexpectedly replaced'}
            if($case.afterStop.state -ne 0 -or $case.cleanupStopHresult -lt 0 -or -not $case.allOwnedFiltersDetachedAfterGraphRelease){throw 'Cleanup/detachment failed'}
            if($case.mode -eq 'stopped') {
                if($case.secondResult -lt 0 -or -not $case.after.secondSinkPresent -or -not $case.after.secondSourcePresent -or $case.after.filterCount -le $case.before.filterCount){throw 'Stopped reload did not retain/add filters'}
                if($case.after.firstRenderedSamples -ne 0 -or $case.after.secondRenderedSamples -ne 0){throw 'Stopped reload decoded samples'}
                if($case.afterReloadPlayback.runHresult -lt 0 -or $case.afterReloadPlayback.current -lt $case.afterReloadPlayback.stop -or $case.afterReloadPlayback.firstRenderedSamples -lt 1 -or $case.afterReloadPlayback.secondRenderedSamples -lt 1){throw 'Retained graph branches did not both play'}
            } elseif($case.mode -eq 'synthetic-partial-failure') {
                if(-not $case.secondLoad.syntheticFailure -or $case.secondResult -ge 0 -or -not $case.after.secondSinkPresent -or $case.after.secondSourcePresent -or $case.after.filterCount -ne $case.before.filterCount+1){throw 'Synthetic partial ownership differs'}
            } else {
                $expectedState=if($case.mode -eq 'paused'){1}else{2}
                if($case.before.state -ne $expectedState -or $case.secondResult -ge 0){throw 'Active graph readiness/rejection differs'}
                if($case.secondLoad.failureStage -notin @('addRenderer','beforeActiveSource')){throw 'Unreviewed active load path'}
            }
            $summaries += [pscustomobject]@{architecture=$architecture;repeat=$repeat;mode=$case.mode;beforeFilters=$case.before.filterCount;afterFilters=$case.after.filterCount;addRenderer=$case.secondLoad.addRenderer;secondResult=$case.secondResult;failureStage=$case.secondLoad.failureStage;safetyGuard=($case.secondLoad.safetyGuard -eq $true);currentBefore=$case.before.current;currentAfter=$case.after.current;stopBefore=$case.before.stop;stopAfter=$case.after.stop;oldFiltersRetained=$true;positionIdentityRetained=$true;cleanupDetached=$true;sourceSha256=$sourceHash;executableSha256=(Get-FileHash -LiteralPath $exe).Hash}
        }
    }
}
$summaries|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'summary.json')
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'native-source-identity.json')
'PASS: 16 numeric reload/failure scenarios; interfaces, partial ownership, verified mute and joined graph release.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
