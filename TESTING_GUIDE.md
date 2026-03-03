# 🧪 Guía Completa para Probar la API

## Opción 1: Swagger UI (Recomendado - Más Fácil)

### Paso 1: Ejecutar la aplicación
```powershell
cd c:\Users\ldelcarpioa\Desktop\maqui_prueba
.\start.ps1
# o manualmente
dotnet run --project src\Presentation\ProductoAPI.Presentation
```

### Paso 2: Abrir Swagger
- Ir a: `https://localhost:5001/swagger`
- O si hay certificado SSL: `https://localhost:5001/swagger`

### Paso 3: Probar Endpoints

#### **Crear Producto (POST)**
1. Buscar endpoint: `POST /api/v1/productos`
2. Click en "Try it out"
3. Ingresar en el Request Body:
```json
{
  "name": "MacBook Pro",
  "status": 1,
  "stock": 15,
  "description": "Laptop ultradelgada de última generación",
  "price": 2499.99
}
```
4. Click en "Execute"
5. Ver respuesta con el producto creado + descuento + precio final

#### **Obtener Producto (GET)**
1. Buscar endpoint: `GET /api/v1/productos/{id}`
2. Click en "Try it out"
3. Ingresar ID: `1` (o el ID del producto creado)
4. Click en "Execute"
5. Ver todos los detalles del producto

#### **Actualizar Producto (PUT)**
1. Buscar endpoint: `PUT /api/v1/productos/{id}`
2. Click en "Try it out"
3. Ingresar ID: `1`
4. Ingresar en Request Body:
```json
{
  "productId": 1,
  "name": "MacBook Pro M3 - Updated",
  "status": 1,
  "stock": 20,
  "description": "Laptop actualizada con chip M3",
  "price": 2299.99
}
```
5. Click en "Execute"

---

## Opción 2: REST Client en VS Code

### Instalación de Extensión
1. Abrir VS Code
2. Click en Extensions (Ctrl+Shift+X)
3. Buscar "REST Client"
4. Instalar la extensión de "Huachao Mao"

### Usar el Archivo de Requests
1. Abrir archivo: `src\Presentation\ProductoAPI.Presentation\requests.http`
2. En cada request aparecerá un link "Send Request"
3. Click en "Send Request"
4. Ver respuesta en panel derecho

### Ejemplo de Request en requests.http
```http
### Crear un Producto
POST https://localhost:5001/api/v1/productos HTTP/1.1
Content-Type: application/json

{
  "name": "iPhone 15",
  "status": 1,
  "stock": 100,
  "description": "Smartphone última generación",
  "price": 999.99
}
```

---

## Opción 3: Postman (Descargable)

### Instalación
1. Descargar desde: https://www.postman.com/downloads/
2. Instalar y crear cuenta

### Crear Request
1. Click en "+ New"
2. Click en "Request"
3. Completar:
   - **Method**: POST
   - **URL**: `https://localhost:5001/api/v1/productos`
   - **Headers**: 
     - Key: `Content-Type`
     - Value: `application/json`
   - **Body** (raw, JSON):
```json
{
  "name": "Samsung Galaxy S24",
  "status": 1,
  "stock": 50,
  "description": "Flagship smartphone",
  "price": 1199.99
}
```
4. Click en "Send"

### Guardar Colección
- Click en "Save"
- Dar nombre: "ProductoAPI Tests"
- Crear carpeta: "Productos"
- Aceptar

---

## Opción 4: cURL (Terminal)

### Crear Producto
```powershell
$body = @{
    name = "Sony PlayStation 5"
    status = 1
    stock = 30
    description = "Gaming console latest gen"
    price = 499.99
} | ConvertTo-Json

$headers = @{
    "Content-Type" = "application/json"
}

$response = Invoke-RestMethod `
    -Uri "https://localhost:5001/api/v1/productos" `
    -Method POST `
    -Headers $headers `
    -Body $body `
    -SkipCertificateCheck

$response | ConvertTo-Json | Write-Host
```

### Obtener Producto
```powershell
$response = Invoke-RestMethod `
    -Uri "https://localhost:5001/api/v1/productos/1" `
    -Method GET `
    -SkipCertificateCheck

$response | ConvertTo-Json | Write-Host
```

### Actualizar Producto
```powershell
$body = @{
    productId = 1
    name = "Sony PlayStation 5 - Updated"
    status = 1
    stock = 25
    description = "Gaming console - stock reduced"
    price = 449.99
} | ConvertTo-Json

$headers = @{
    "Content-Type" = "application/json"
}

$response = Invoke-RestMethod `
    -Uri "https://localhost:5001/api/v1/productos/1" `
    -Method PUT `
    -Headers $headers `
    -Body $body `
    -SkipCertificateCheck

$response | ConvertTo-Json | Write-Host
```

---

## Respuestas Esperadas

### Crear Producto (201 Created)
```json
{
  "productId": 1,
  "name": "MacBook Pro",
  "statusName": "Active",
  "stock": 15,
  "description": "Laptop ultradelgada de última generación",
  "price": 2499.99,
  "discount": 1,
  "finalPrice": 2474.99
}
```

### Obtener Producto (200 OK)
```json
{
  "productId": 1,
  "name": "MacBook Pro",
  "statusName": "Active",
  "stock": 15,
  "description": "Laptop ultradelgada de última generación",
  "price": 2499.99,
  "discount": 1,
  "finalPrice": 2474.99
}
```

### Errores

#### Validación fallida (400 Bad Request)
```json
{
  "message": "Validation failed",
  "errors": [
    {
      "field": "Status",
      "message": "El estado debe ser 0 (Inactivo) o 1 (Activo)"
    }
  ]
}
```

#### Producto no encontrado (404 Not Found)
```json
{
  "message": "Producto con ID 999 no encontrado"
}
```

---

## 🔍 Verifying Response Fields

### ProductoResponse contiene:
- **productId**: Identificador único del producto
- **name**: Nombre del producto
- **statusName**: "Active" o "Inactive" (del caché)
- **stock**: Cantidad en inventario
- **description**: Descripción del producto
- **price**: Precio original
- **discount**: Porcentaje de descuento (0-100)
- **finalPrice**: Precio calculado = Price * (100 - Discount) / 100

---

## 📊 Casos de Prueba

### Caso 1: Crear y obtener un producto
1. Crear un producto con POST
2. Copiar el `productId` de la respuesta
3. Usar ese ID en GET para obtenerlo

### Caso 2: Validación - Status inválido
1. Intentar crear producto con status = 5
2. Ver error de validación

### Caso 3: Validación - Precio cero
1. Intentar crear producto con price = 0
2. Ver error de validación

### Caso 4: Actualizar un producto
1. Crear un producto
2. Actualizar su nombre y precio
3. GET para verificar cambios

### Caso 5: Obtener producto inexistente
1. Intentar GET con ID = 999
2. Ver error 404

---

## 📂 Ver Logs

Los logs de requests se guardan en:
```
logs/requests-YYYY-MM-DD.txt
```

Ejemplo de contenido:
```
2026-03-03 14:30:45.123 [INF] Method: POST, Path: /api/v1/productos, Duration: 45ms, StatusCode: 201
2026-03-03 14:31:22.456 [INF] Method: GET, Path: /api/v1/productos/1, Duration: 18ms, StatusCode: 200
2026-03-03 14:32:10.789 [INF] Method: PUT, Path: /api/v1/productos/1, Duration: 52ms, StatusCode: 200
```

---

## 🎓 Aprender Más

- Swagger/OpenAPI: http://swagger.io/
- REST API Best Practices: https://restfulapi.net/
- HTTP Status Codes: https://developer.mozilla.org/en-US/docs/Web/HTTP/Status

---

¡Listo para probar la API! 🚀
