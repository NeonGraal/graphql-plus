param(
  [switch]$Verify,
  [switch]$OnlyDprint
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

New-Item -ItemType Directory -Path "format" -Force | Out-Null

$DprintArgs = if ($Verify) { @("check", "--list-different") } else { @("fmt", ".") }
& dprint @DprintArgs
$dprintStatus = $LASTEXITCODE

if ($OnlyDprint) { exit $dprintStatus }

$analyzer = Get-Module -ListAvailable -Name PSScriptAnalyzer |
  Where-Object { $_.Version -ge [version]'1.24.0' } |
  Select-Object -First 1
if (-not $analyzer) {
  $installCommand = 'Install-Module -Name PSScriptAnalyzer -RequiredVersion 1.24.0 -Scope CurrentUser'
  throw "PSScriptAnalyzer 1.24.0 or later is required. Install it with: $installCommand"
}
Import-Module PSScriptAnalyzer -MinimumVersion 1.24.0 -ErrorAction Stop

$settingsPath = Join-Path $PSScriptRoot 'scripts/PowerShell.settings.psd1'
$scriptFiles = Get-ChildItem -Path $PSScriptRoot -Recurse -File -Include '*.ps1', '*.psm1', "*.psd1"
$unformatted = [System.Collections.Generic.List[string]]::new()
foreach ($file in $scriptFiles) {
  $original = Get-Content -LiteralPath $file.FullName -Raw -Encoding utf8
  $formatted = Invoke-Formatter -ScriptDefinition $original -Settings $settingsPath
  $normalizedOriginal = $original -replace "`r`n|`r", "`n"
  $normalizedFormatted = $formatted -replace "`r`n|`r", "`n"
  if ($normalizedFormatted -cne $normalizedOriginal) {
    if ($Verify) {
      $unformatted.Add($file.FullName)
    } else {
      $lineEnding = if ($original.Contains("`r`n")) { "`r`n" } else { "`n" }
      $formattedText = $normalizedFormatted -replace "`n", $lineEnding
      Set-Content -LiteralPath $file.FullName -Value $formattedText -NoNewline -Encoding utf8
    }
  }
}
if ($unformatted.Count -gt 0) {
  throw "PowerShell files need formatting:`n$($unformatted -join "`n")"
}

$formatStatus = if ($dprintStatus -eq 0) { 0 } else { 1 }
$dotnetVerifyArgs = @()
if ($Verify) {
  $dotnetVerifyArgs += "--verify-no-changes"
}

& dotnet format whitespace --verbosity detailed @dotnetVerifyArgs --report format/whitespace-report.json GqlPlus.slnx
if ($LASTEXITCODE -ne 0) { $formatStatus = 1 }
& dotnet format style --verbosity detailed --severity info @dotnetVerifyArgs --report format/style-report.json GqlPlus.slnx
if ($LASTEXITCODE -ne 0) { $formatStatus = 1 }
& dotnet format analyzers --verbosity detailed --severity info @dotnetVerifyArgs --report format/analyzers-report.json GqlPlus.slnx
if ($LASTEXITCODE -ne 0) { $formatStatus = 1 }
exit $formatStatus
