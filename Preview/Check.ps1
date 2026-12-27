param([string]$Compiler)
$ErrorActionPreference = 'Stop'
$base = Split-Path -Parent $PSScriptRoot
if (!$Compiler) {
    $finder = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path $finder) {
        $Compiler = & $finder -latest -products '*' -find 'MSBuild\**\Bin\Roslyn\csc.exe' | Select-Object -First 1
    }
}
if (!$Compiler -or !(Test-Path $Compiler)) { throw 'Supply -Compiler with a Roslyn csc.exe path.' }
$bin = Join-Path $base 'Builds\Preview'
[IO.Directory]::CreateDirectory($bin) | Out-Null
$core = (Get-ChildItem (Join-Path $base 'Assets\Scripts') -Filter '*.cs' -Recurse | Where-Object FullName -NotMatch 'UnityBridge').FullName
foreach ($target in 'Mechanics','RouteTests','Windows') {
    $source = Join-Path $PSScriptRoot "$target.cs"
    if ($target -eq 'Windows') {
        $exe = Join-Path $bin 'Nightwire-Preview.exe'
        & $Compiler /nologo /optimize+ /target:winexe "/out:$exe" /r:System.Drawing.dll /r:System.Windows.Forms.dll $core $source
    } else {
        $exe = Join-Path $bin "$target.exe"
        & $Compiler /nologo "/out:$exe" $core $source
    }
    if ($LASTEXITCODE -ne 0) { throw "Compile failed for $target" }
    if ($target -eq 'Windows') { continue }
    if ($target -eq 'Mechanics') { & $exe (Join-Path $bin 'TestData') } else { & $exe }
    if ($LASTEXITCODE -ne 0) { throw "Test failed for $target" }
}
Write-Output "Preview ready in $bin"
