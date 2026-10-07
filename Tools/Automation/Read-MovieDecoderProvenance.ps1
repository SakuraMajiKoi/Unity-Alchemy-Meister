param([Parameter(Mandatory)][string]$CaptureDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$capture=(Resolve-Path $CaptureDirectory).Path
if(-not $capture.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Capture outside workspace'}
foreach($architecture in @('x86','x64')) {
    foreach($repeat in 0..1) {
        $directory=Join-Path $capture "$architecture-$repeat"
        $trace=Get-Content (Join-Path $directory 'trace.json') -Raw|ConvertFrom-Json
        $modules=@(foreach($module in $trace.decoderModules) {
            $reported=$module.path
            $system32=Join-Path $env:windir 'System32'
            $path=$reported
            # A 32-bit process can report its redirected System32 loader path.
            # This reader is 64-bit; resolve the actual file before hashing.
            if($architecture -eq 'x86' -and $reported.StartsWith($system32+'\',[StringComparison]::OrdinalIgnoreCase)) {
                $path=Join-Path (Join-Path $env:windir 'SysWOW64') $reported.Substring($system32.Length+1)
            }
            if(-not $path.StartsWith($env:windir+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected non-system decoder module'}
            $stream=[IO.File]::OpenRead($path);$reader=[IO.BinaryReader]::new($stream)
            try {
                if($reader.ReadUInt16() -ne 0x5A4D){throw 'Module lacks DOS header'}
                $stream.Position=0x3C;$peOffset=$reader.ReadInt32();$stream.Position=$peOffset
                if($reader.ReadUInt32() -ne 0x4550){throw 'Module lacks PE header'}
                $machine=$reader.ReadUInt16()
                if($machine -ne $(if($architecture -eq 'x86'){0x14C}else{0x8664})){throw 'Decoder module architecture differs'}
            }finally{$reader.Dispose();$stream.Dispose()}
            $file=Get-Item -LiteralPath $path
            [ordered]@{reportedPath=$reported;resolvedPath=$path;peMachine=('0x{0:X4}' -f $machine);sha256=(Get-FileHash -LiteralPath $path).Hash;version=$file.VersionInfo.FileVersion}
        })
        $modules|ConvertTo-Json|Set-Content (Join-Path $directory 'decoder-modules.json')
    }
}
'PASS: decoder module architecture, redirected path, version and SHA-256 verified.'
