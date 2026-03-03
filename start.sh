#!/bin/bash
# Script para ejecutar el proyecto ProductoAPI en Linux/Mac
# Para Windows, usar: .\start.ps1

set -e

echo "========================================="
echo "ProductoAPI - Rest API en .NET Core"
echo "========================================="
echo ""

# Verificar que .NET esté instalado
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK no está instalado"
    echo "Descárgalo desde: https://dotnet.microsoft.com/download"
    exit 1
fi

echo "✅ .NET SDK instalado"
dotnet --version
echo ""

# Restaurar dependencias
echo "📦 Restaurando dependencias..."
dotnet restore
echo "✅ Dependencias restauradas"
echo ""

# Compilar
echo "🔨 Compilando proyecto..."
dotnet build
if [ $? -ne 0 ]; then
    echo "❌ Error en la compilación"
    exit 1
fi
echo "✅ Compilación exitosa"
echo ""

# Ejecutar
echo "🚀 Iniciando aplicación..."
echo "📡 API disponible en: https://localhost:5001"
echo "📚 Swagger UI en: https://localhost:5001/swagger"
echo ""
echo "Presiona Ctrl+C para detener la aplicación"
echo ""

cd src/Presentation/ProductoAPI.Presentation
dotnet run
