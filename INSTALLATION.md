# Instrucciones Detalladas de Instalación y Ejecución

## 📋 Requisitos del Sistema

- **Windows 10/11** o **Linux/Mac**
- **.NET SDK 10.0** instalado
- **Git** instalado (opcional, para clonar)
- **Visual Studio 2022** o **VS Code** (opcional)
- **8 GB de RAM** mínimo
- **500 MB de espacio en disco**

## 🔍 Verificar Instalación

```powershell
# Verificar versión de .NET
dotnet --version

# Verificar git (si está instalado)
git --version
```

## 🚀 Pasos para Ejecutar

### Opción 1: Desde PowerShell/Terminal

#### 1. Navegar a la carpeta del proyecto
```powershell
cd c:\Users\ldelcarpioa\Desktop\maqui_prueba
```

#### 2. Restaurar dependencias
```powershell
dotnet restore
```

#### 3. Compilar el proyecto
```powershell
dotnet build
```

#### 4. Ejecutar la aplicación
```powershell
cd src\Presentation\ProductoAPI.Presentation
dotnet run
```

La aplicación estará disponible en: **https://localhost:5001**

#### 5. Acceder a Swagger UI
Abrir navegador en: **https://localhost:5001/swagger**

---

### Opción 2: Desde Visual Studio 2022

1. Abrir Visual Studio 2022
2. Click en "Open a project or solution"
3. Seleccionar `ProductoAPI.sln`
4. Click en "Build > Build Solution"
5. Seleccionar el proyecto "ProductoAPI.Presentation" como proyecto de inicio
6. Presionar `F5` o Click en el botón de Play

---

### Opción 3: Desde VS Code

1. Abrir VS Code
2. Abrir la carpeta del proyecto
3. Abrir terminal integrada (Ctrl + `)
4. Ejecutar:
   ```powershell
   dotnet run --project src\Presentation\ProductoAPI.Presentation
   ```

---

## 🧪 Ejecutar Tests

```powershell
# Ejecutar todos los tests
dotnet test

# Ejecutar tests de un proyecto específico
dotnet test src\Tests\ProductoAPI.Tests

# Con cobertura de código
dotnet test src\Tests\ProductoAPI.Tests --collect:"XPlat Code Coverage"
```

---

## 📝 Usar la API

### Via Swagger (Recomendado)
1. Ir a `https://localhost:5001/swagger`
2. Hacer click en "Try it out" en cada endpoint
3. Ingresar datos y ejecutar

### Via cURL
```powershell
# Crear producto
$body = @{
    name = "Laptop"
    status = 1
    stock = 50
    description = "Laptop de alto performance"
    price = 1200
} | ConvertTo-Json

$response = Invoke-WebRequest `
    -Uri "https://localhost:5001/api/v1/productos" `
    -Method POST `
    -Headers @{"Content-Type"="application/json"} `
    -Body $body `
    -SkipCertificateCheck

$response.Content | ConvertFrom-Json | ConvertTo-Json
```

### Via Postman (Descarga desde postman.com)
1. Crear una nueva Request
2. Método: POST
3. URL: `https://localhost:5001/api/v1/productos`
4. Headers: `Content-Type: application/json`
5. Body (JSON):
```json
{
  "name": "Monitor Samsung",
  "status": 1,
  "stock": 20,
  "description": "Monitor 4K",
  "price": 500
}
```

---

## 🔍 Revisar Logs

Los logs de requests se guardan en: `logs/requests-YYYY-MM-DD.txt`

```powershell
# Ver últimos logs
Get-Content "logs\requests-$(Get-Date -Format 'yyyy-MM-dd').txt" | tail -20
```

---

## 🗄️ Base de Datos

La base de datos SQLite se crea automáticamente en: `productos.db`

Para reiniciar la BD (eliminar datos):
```powershell
# Eliminar la BD
Remove-Item productos.db

# La próxima ejecución la recreará vacía
dotnet run --project src\Presentation\ProductoAPI.Presentation
```

---

## 🛑 Troubleshooting

### Error: "No compatible SDK found"
```powershell
# Verificar SDKs instalados
dotnet --list-sdks

# Si necesitas .NET 10.0, descargarlo desde:
# https://dotnet.microsoft.com/download
```

### Error: "Port 5001 already in use"
```powershell
# Encontrar proceso usando puerto 5001
Get-NetTCPConnection -LocalPort 5001

# Matar el proceso (reemplazar PID con el PID encontrado)
Stop-Process -Id <PID> -Force
```

### Error: "Certificate validation failed"
Esto es normal en desarrollo. En los ejemplos de cURL anterior incluimos `-SkipCertificateCheck`

---

## 📚 Documentación Adicional

- README.md - Documentación del proyecto
- SETUP_GITHUB.md - Cómo subir a GitHub
- Swagger UI - Documentación interactiva de la API

---

¡Estás listo para desarrollar! 🎉
