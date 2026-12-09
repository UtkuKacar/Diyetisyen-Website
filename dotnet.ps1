# Prefer the workspace-local SDK; otherwise use a compatible installed SDK.
$ErrorActionPreference = 'Stop'
$taskWorkspace = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$localSdk = Join-Path $taskWorkspace 'work\dotnet\dotnet.exe'
$env:DOTNET_CLI_HOME = Join-Path $taskWorkspace 'work\dotnet-home'
$env:NUGET_PACKAGES = Join-Path $taskWorkspace 'work\nuget-packages'
$env:NUGET_HTTP_CACHE_PATH = Join-Path $taskWorkspace 'work\nuget-http-cache'
$env:NUGET_SCRATCH = Join-Path $taskWorkspace 'work\nuget-scratch'
$env:VSTEST_ARTIFACTS_DIRECTORY = Join-Path $taskWorkspace 'work\test-artifacts'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = '0'
$sdkCommand = if (Test-Path -LiteralPath $localSdk) { $localSdk } else { (Get-Command dotnet -ErrorAction Stop).Source }
$env:DOTNET_ROOT = Split-Path $sdkCommand -Parent
Push-Location $PSScriptRoot
try {
    & $sdkCommand @args
    $commandExitCode = $LASTEXITCODE
}
finally {
    Pop-Location
}
exit $commandExitCode
