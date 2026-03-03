# Script para ejecutar el proyecto ProductoAPI en Windows
# Para Linux/Mac, usar: ./start.sh

Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "ProductoAPI - Rest API en .NET Core" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Cyan
Write-Host ""

# Verificar que .NET esté instalado
$dotnetCheck = dotnet --version
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ .NET SDK no está instalado" -ForegroundColor Red
    Write-Host "Descárgalo desde: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

Write-Host "✅ .NET SDK instalado" -ForegroundColor Green
Write-Host $dotnetCheck
Write-Host ""

# Restaurar dependencias
Write-Host "📦 Restaurando dependencias..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error al restaurar dependencias" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Dependencias restauradas" -ForegroundColor Green
Write-Host ""

# Compilar
Write-Host "🔨 Compilando proyecto..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error en la compilación" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Compilación exitosa" -ForegroundColor Green
Write-Host ""

# Ejecutar
Write-Host "🚀 Iniciando aplicación..." -ForegroundColor Green
Write-Host "📡 API disponible en: https://localhost:5001" -ForegroundColor Blue
Write-Host "📚 Swagger UI en: https://localhost:5001/swagger" -ForegroundColor Blue
Write-Host ""
Write-Host "Presiona Ctrl+C para detener la aplicación" -ForegroundColor Yellow
Write-Host ""

Set-Location src\Presentation\ProductoAPI.Presentation
dotnet run
