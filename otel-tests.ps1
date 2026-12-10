[CmdletBinding()]
param (
  [switch]$Keep = $false
)

dotnet publish -r win-x64 -o .\publish

if (!$Keep) {
  Remove-Item .\auto-logs\ -Force -Recurse -ErrorAction Ignore
}

Invoke-InLocation .\publish {
  dotnet vstest .\GqlPlus.*Tests.dll /settings:../otel.runsettings
}
