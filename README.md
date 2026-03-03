# Producto API - .NET Core REST API

## Descripción

API RESTful desarrollada en **.NET Core 10.0** para la gestión de productos. El proyecto implementa patrones de arquitectura modernos, principios SOLID, Clean Code, y utiliza un enfoque TDD (Test-Driven Development).

## 🏗️ Arquitectura

El proyecto está estructurado en **arquitectura de N-capas** siguiendo las mejores prácticas:

```
ProductoAPI/
├── src/
│   ├── Domain/                      # Capa de Dominio (Entidades, Interfaces)
│   │   └── ProductoAPI.Domain/
│   │       ├── Entities/            # Entidades del negocio
│   │       └── Interfaces/          # Contratos (Abstracción)
│   │
│   ├── Application/                 # Capa de Aplicación (Casos de Uso, DTOs)
│   │   └── ProductoAPI.Application/
│   │       ├── Commands/            # Comandos CQRS
│   │       ├── Queries/             # Queries CQRS
│   │       ├── Handlers/            # Handlers MediatR
│   │       ├── DTOs/                # Data Transfer Objects
│   │       └── Validators/          # Validadores FluentValidation
│   │
│   ├── Infrastructure/              # Capa de Infraestructura (Persistencia, Servicios)
│   │   └── ProductoAPI.Infrastructure/
│   │       ├── Data/                # DbContext, Migraciones
│   │       ├── Repositories/        # Repository Pattern
│   │       ├── Services/            # Servicios (Caché, Descuentos)
│   │       └── Logging/             # Logging
│   │
│   ├── Presentation/                # Capa de Presentación (API)
│   │   └── ProductoAPI.Presentation/
│   │       ├── Controllers/         # Controladores REST
│   │       ├── Middleware/          # Middlewares personalizados
│   │       ├── Program.cs           # Configuración e inyección de dependencias
│   │       └── appsettings.json     # Configuración
│   │
│   └── Tests/                       # Capa de Tests
│       └── ProductoAPI.Tests/
│           └── Handlers/            # Tests unitarios
│
└── ProductoAPI.sln                  # Solución Visual Studio
```

## 🎯 Patrones Implementados

### 1. **CQRS (Command Query Responsibility Segregation)**
Separación entre comandos (escritura) y queries (lectura):
- **Comandos**: CreateProductoCommand, UpdateProductoCommand
- **Queries**: GetProductoByIdQuery
- **Handlers**: Contienen la lógica de negocio

### 2. **Mediator Pattern** (MediatR)
Desacoplamiento de la lógica de negocio:
- Los controladores envían requests a través de MediatR
- Los handlers procesan la requests de forma aislada
- Fácil mantenimiento y testing

### 3. **Repository Pattern**
Abstracción del acceso a datos:
- Interface `IProductoRepository` define el contrato
- `ProductoRepository` implementa la lógica de persistencia
- Mayor testabilidad y flexibilidad

### 4. **Dependency Injection**
Inyección de dependencias en el programa principal:
```csharp
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoStatusCache, ProductoStatusCacheService>();
builder.Services.AddScoped<IDiscountService, DiscountService>();
```

### 5. **Validación Fluida (FluentValidation)**
Validadores reutilizables y mantenibles:
- `CreateProductoRequestValidator`
- `UpdateProductoRequestValidator`
- Mensajes de error claros y localizables

## 📋 Principios SOLID Aplicados

- **S - Single Responsibility**: Cada clase tiene una única responsabilidad
- **O - Open/Closed**: Abierto para extensión, cerrado para modificación
- **L - Liskov Substitution**: Los servicios son intercambiables a través de interfaces
- **I - Interface Segregation**: Interfaces específicas y pequeñas
- **D - Dependency Inversion**: Dependencia en abstracciones, no en implementaciones

## 🔑 Funcionalidades Principales

### 1. **CRUD de Productos**
- ✅ `POST /api/v1/productos` - Crear producto
- ✅ `GET /api/v1/productos/{id}` - Obtener producto por ID
- ✅ `PUT /api/v1/productos/{id}` - Actualizar producto

### 2. **Logging de Requests**
- Tiempo de respuesta registrado en archivo: `logs/requests-YYYY-MM-DD.txt`
- Formato: `Method, Path, Duration (ms), StatusCode`
- Implementado vía middleware personalizado

### 3. **Caché de Diccionario de Estados**
- Diccionario Status/StatusName cacheado por 5 minutos
- Status: 0 = "Inactive", 1 = "Active"
- Implementado con `IMemoryCache` de Microsoft

### 4. **Integración con Servicio Externo**
- Obtiene descuentos desde servicio externo (simulado)
- Calcula: `FinalPrice = Price * (100 - Discount) / 100`
- Manejo de errores con valores por defecto

### 5. **Persistencia Local**
- Base de datos SQLite local: `productos.db`
- EntityFramework Core para ORM
- Campos: ProductId, Name, Status, Stock, Description, Price, CreatedAt, UpdatedAt

### 6. **Documentación API (Swagger)**
- Swagger/OpenAPI integrado
- Accesible en: `https://localhost:5001/`
- Documentación XML de métodos incluida

## 🚀 Cómo Levantar el Proyecto

### Requisitos Previos
- **SDK de .NET 10.0** (instalado)
- **Visual Studio 2022** o VS Code (opcional)
- **PowerShell** o terminal compatible

### Paso 1: Clonar o Descargar el Proyecto
```powershell
cd c:\Users\ldelcarpioa\Desktop\maqui_prueba
```

### Paso 2: Restaurar Dependencias
```powershell
dotnet restore
```

### Paso 3: Aplicar Migraciones (Opconal - Se aplica automáticamente)
```powershell
cd src\Presentation\ProductoAPI.Presentation
dotnet ef database update
```

### Paso 4: Ejecutar la Aplicación
```powershell
cd src\Presentation\ProductoAPI.Presentation
dotnet run
```

La API estará disponible en: `https://localhost:5001`

### Paso 5: Acceder a Swagger
Abrir navegador en: `https://localhost:5001/`

## 📦 Dependencias Principales

### Paquetes NuGet
- **MediatR**: Patrón Mediator
- **MediatR.Extensions.Microsoft.DependencyInjection**: Integración con DI
- **FluentValidation**: Validación fluida
- **Swashbuckle.AspNetCore**: Documentación Swagger
- **EntityFrameworkCore**: ORM
- **EntityFrameworkCore.Sqlite**: Proveedor de BD
- **Serilog**: Logging estructurado
- **xUnit**: Testing
- **Moq**: Mocking para tests
- **FluentAssertions**: Assertions fluidas

### Versión de .NET
- **.NET 10.0**

## 🧪 Tests Unitarios

Los tests están ubicados en `src/Tests/ProductoAPI.Tests/`

### Ejecución de Tests
```powershell
cd src\Tests\ProductoAPI.Tests
dotnet test
```

### Cobertura de Tests
- ✅ CreateProductoCommandHandler
  - Creación exitosa de producto
  - Validación de status inválido
  - Validación de precio cero

- ✅ GetProductoByIdQueryHandler
  - Obtención exitosa de producto
  - Manejo de producto no encontrado
  - Cálculo correcto de precio final

## 📊 HTTP Status Codes Implementados

| Endpoint | Método | Status Code | Descripción |
|----------|--------|-------------|------------|
| `/api/v1/productos` | POST | 201 Created | Producto creado exitosamente |
| `/api/v1/productos` | POST | 400 Bad Request | Validación fallida |
| `/api/v1/productos/{id}` | GET | 200 OK | Producto encontrado |
| `/api/v1/productos/{id}` | GET | 404 Not Found | Producto no encontrado |
| `/api/v1/productos/{id}` | PUT | 200 OK | Producto actualizado |
| `/api/v1/productos/{id}` | PUT | 404 Not Found | Producto no encontrado |
| `/api/v1/productos/{id}` | PUT | 400 Bad Request | Validación fallida |

## 📝 Archivo de Logs

Los logs de requests se guardan en: `logs/requests-YYYY-MM-DD.txt`

**Formato de log:**
```
2026-03-03 14:30:45.123 [INF] Method: POST, Path: /api/v1/productos, Duration: 45ms, StatusCode: 201
2026-03-03 14:31:22.456 [INF] Method: GET, Path: /api/v1/productos/1, Duration: 18ms, StatusCode: 200
2026-03-03 14:32:10.789 [ERR] Method: PUT, Path: /api/v1/productos/999, Duration: 12ms, StatusCode: 404, Error: Producto no encontrado
```

## 🔐 Seguridad

**Consideraciones implementadas:**
- Validación automática de entrada
- Manejo de excepciones con mensajes seguros
- CORS configurado para desarrollo
- Inyección de dependencias para mayor control

## 🎨 Principios de Clean Code

1. **Nombres significativos**: Classes, métodos y variables con nombres descriptivos
2. **Funciones pequeñas**: Cada función hace una cosa y la hace bien
3. **Comentarios útiles**: XML documentation para métodos públicos
4. **Manejo de errores**: Try-catch y validaciones apropiadas
5. **DRY (Don't Repeat Yourself)**: Código reutilizable y modular
6. **Testing**: Tests unitarios para componentes críticos

## 🌐 Llamadas de Ejemplo

### Crear Producto
```http
POST /api/v1/productos HTTP/1.1
Content-Type: application/json

{
  "name": "Laptop HP",
  "status": 1,
  "stock": 50,
  "description": "Laptop de alto desempeño",
  "price": 1200.00
}
```

**Response (201 Created):**
```json
{
  "productId": 1,
  "name": "Laptop HP",
  "statusName": "Active",
  "stock": 50,
  "description": "Laptop de alto desempeño",
  "price": 1200.00,
  "discount": 2,
  "finalPrice": 1176.00
}
```

### Obtener Producto
```http
GET /api/v1/productos/1 HTTP/1.1
```

**Response (200 OK):**
```json
{
  "productId": 1,
  "name": "Laptop HP",
  "statusName": "Active",
  "stock": 50,
  "description": "Laptop de alto desempeño",
  "price": 1200.00,
  "discount": 2,
  "finalPrice": 1176.00
}
```

### Actualizar Producto
```http
PUT /api/v1/productos/1 HTTP/1.1
Content-Type: application/json

{
  "productId": 1,
  "name": "Laptop HP Actualizada",
  "status": 1,
  "stock": 25,
  "description": "Producto actualizado",
  "price": 1100.00
}
```

## 📚 Referencias de Arquitectura

Este proyecto está inspirado en:
- Microsoft Clean Architecture (Charles Talent)
- Domain-Driven Design (Eric Evans)
- Clean Code: A Handbook of Agile Software Craftsmanship (Robert C. Martin)

## 👨‍💻 Contribuciones

El proyecto está listo para extensiones futuras:
- Agregar más entidades de negocio
- Implementar paginación en listados
- Agregar autenticación y autorización
- Implementar rate limiting
- Agregar más tests de integración

## 📄 Licencia

Este proyecto es de código abierto y disponible bajo licencia MIT.

---

**Desarrollado con ❤️ usando .NET Core 10.0**
