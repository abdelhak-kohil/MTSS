$ErrorActionPreference = "Stop"
$CertDir = Join-Path (Split-Path -Parent $PSScriptRoot) "nginx\certs"
New-Item -ItemType Directory -Force -Path $CertDir | Out-Null

$opensslCmd = Get-Command openssl -ErrorAction SilentlyContinue
if ($opensslCmd) {
    $openssl = $opensslCmd.Source
} elseif (Test-Path "C:\Program Files\Git\usr\bin\openssl.exe") {
    $openssl = "C:\Program Files\Git\usr\bin\openssl.exe"
} else {
    throw "openssl introuvable dans PATH ni dans Git for Windows."
}

$keyPath = Join-Path $CertDir "mtss.key"
$crtPath = Join-Path $CertDir "mtss.crt"

& $openssl req -x509 -nodes -days 365 -newkey rsa:2048 `
    -keyout $keyPath `
    -out $crtPath `
    -subj "/CN=mtss.local/O=MTSS Lab/C=FR" `
    -addext "subjectAltName=DNS:localhost,DNS:mtss.local,IP:127.0.0.1"

if ($LASTEXITCODE -ne 0 -or -not (Test-Path $crtPath) -or -not (Test-Path $keyPath)) {
    throw "Echec de generation des certificats TLS locaux (code=$LASTEXITCODE)."
}

Write-Host "Certificats TLS locaux generes dans $CertDir" -ForegroundColor Green
