$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$references = foreach ($dll in 'SolidWorks.Interop.sldworks.dll','SolidWorks.Interop.swconst.dll') {
    $path = Join-Path $PSScriptRoot $dll
    if (!(Test-Path -LiteralPath $path)) { throw "Missing interop assembly $dll" }
    "/reference:$path"
}
foreach ($name in 'R11','Finish') {
    & $compiler /nologo @references "/out:$PSScriptRoot\$name.exe" "$PSScriptRoot\$name.cs"
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed for $name" }
}
