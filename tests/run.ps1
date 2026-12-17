$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$framework = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$target = Join-Path $env:TEMP ("StroyChecks-" + [guid]::NewGuid())
New-Item $target -ItemType Directory | Out-Null
Copy-Item "$root\src\bin\Release\Stroy.exe","$root\src\bin\Release\Seed" $target -Recurse
Push-Location $target
try {
    & "$framework\csc.exe" /nologo /out:Checks.exe /r:Stroy.exe /r:"$framework\WPF\PresentationFramework.dll" /r:"$framework\WPF\PresentationCore.dll" /r:"$framework\WPF\WindowsBase.dll" /r:"$framework\System.Xaml.dll" "$PSScriptRoot\Checks.cs"
    if ($LASTEXITCODE) {throw 'Compilation failed'}
    & .\Checks.exe
    if ($LASTEXITCODE) {throw 'Checks failed'}
} finally {
    Pop-Location
    Write-Output "Artifacts: $target"
}