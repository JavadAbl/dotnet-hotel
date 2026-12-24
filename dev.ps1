$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$webRoot = Join-Path $repoRoot "src/Web"
$backend = $null
$frontend = $null

Push-Location $repoRoot
try {
    docker compose -f compose.dev.yml up -d

    $env:ASPNETCORE_ENVIRONMENT = "Development"
    $env:ASPNETCORE_URLS = "http://localhost:3000"

    $backend = Start-Process `
        -FilePath "dotnet" `
        -ArgumentList @("run", "--project", "src/Server/DotnetHotel.Api") `
        -WorkingDirectory $repoRoot `
        -PassThru

    $frontend = Start-Process `
        -FilePath "npm.cmd" `
        -ArgumentList @("run", "dev") `
        -WorkingDirectory $webRoot `
        -PassThru

    while (-not $backend.HasExited -and -not $frontend.HasExited) {
        Start-Sleep -Seconds 1
        $backend.Refresh()
        $frontend.Refresh()
    }
}
finally {
    foreach ($process in @($backend, $frontend)) {
        if ($null -ne $process -and -not $process.HasExited) {
            Stop-Process -Id $process.Id -Force
        }
    }

    Pop-Location
}
