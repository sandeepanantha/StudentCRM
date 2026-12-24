param(
    [Parameter(Mandatory=$false)][ValidateSet('delegated','solo','status')] $Mode = 'status',
    [Parameter(Mandatory=$false)] [switch]$Force
)

$settingsPath = ".pi/settings.json"
$defaultAgentKey = "defaultAgent"

if ($Mode -eq 'status') {
    $settings = Get-Content $settingsPath | ConvertFrom-Json
    $currentDefault = $settings.$defaultAgentKey
    $reachable8080 = $false
    try { $reachable8080 = (Invoke-WebRequest -Uri 'http://127.0.0.1:8080/v1/models' -TimeoutSec 3 -UseBasicParsing).StatusCode -eq 200 } catch { }
    $reachable8082 = $false
    try { $reachable8082 = (Invoke-WebRequest -Uri 'http://127.0.0.1:8082/v1/models' -TimeoutSec 3 -UseBasicParsing).StatusCode -eq 200 } catch { }
    Write-Host "Current default agent: $currentDefault"
    Write-Host "Basalt (8080) reachable: $reachable8080"
    Write-Host "Llama (8082) reachable: $reachable8082"
    if (-not $reachable8082) {
        Write-Host "\nRecommendation: Switch to solo mode for reliability. Llama is down."
    }
    Write-Host "\nNext step: Restart pi / use /agent to switch mid-session."
} elseif ($Mode -eq 'solo') {
    $settings = Get-Content $settingsPath | ConvertFrom-Json
    $settings.$defaultAgentKey = 'orchestrator-solo'
    $settings | ConvertTo-Json -Depth 10 | Out-File $settingsPath -Encoding UTF8
    Write-Host "Default agent set to orchestrator-solo."
} elseif ($Mode -eq 'delegated') {
    $settings = Get-Content $settingsPath | ConvertFrom-Json
    $settings.$defaultAgentKey = 'orchestrator'
    $settings | ConvertTo-Json -Depth 10 | Out-File $settingsPath -Encoding UTF8
    Write-Host "Default agent restored to orchestrator."
}

if ($Force) {
    Write-Host "Forced change applied."
}