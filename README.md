# Producto API - .NET Core REST API

## Descripcion

API RESTful desarrollada en .NET Core 10.0 para la gestion de productos. El proyecto implementa patrones de arquitectura modernos, principios SOLID, Clean Code, y utiliza un enfoque TDD (Test-Driven Development).

## Arquitectura

El proyecto esta estructurado en arquitectura de N-capas siguiendo las mejores practicas:

```
ProductoAPI/
├── src/
│   ├── Domain/                      # Capa de Dominio (Entidades, Interfaces)
│   ├── Application/                 # Capa de Aplicacion (Casos de Uso, DTOs)
│   ├── Infrastructure/              # Capa de Infraestructura (Persistencia, Servicios)
│   ├── Presentation/                # Capa de Presentacion (API)
│   └── Tests/                       # Tests unitarios
│
└── ProductoAPI.sln                  # Solucion Visual Studio
```

## Patrones Implementados

CQRS (Command Query Responsibility Segregation)
- Separacion entre comandos (escritura) y queries (lectura)
- Handlers: CreateProductoCommandHandler, UpdateProductoCommandHandler, GetProductoByIdQueryHandler

Mediator Pattern (MediatR)
- Desacoplamiento de la logica de negocio
- Los controladores envian requests a traves de MediatR

Repository Pattern
- Interface: IProductoRepository
- Implementacion: ProductoRepository
- Abstraccion del acceso a datos

Dependency Injection
- Inyeccion de dependencias en Program.cs
- Mayor testabilidad y flexibilidad

Validacion Fluida (FluentValidation)
- CreateProductoRequestValidator
- UpdateProductoRequestValidator

## Principios SOLID Aplicados

Single Responsibility: Cada clase tiene una única responsabilidad
Open/Closed: Abierto para extension, cerrado para modificacion
Liskov Substitution: Los servicios son intercambiables a traves de interfaces
Interface Segregation: Interfaces especificas y pequenas
Dependency Inversion: Dependencia en abstracciones, no en implementaciones

## Funcionalidades Principales

INSERT (POST)
- Endpoint: POST /api/v1/productos
- Crear nuevo producto
- Response: 201 Created

UPDATE (PUT)
- Endpoint: PUT /api/v1/productos/{id}
- Actualizar producto existente
- Response: 200 OK

GET BY ID (GET)
- Endpoint: GET /api/v1/productos/{id}
- Obtener producto por ID
- Retorna: StatusName (desde cache), Descuento (servicio externo), FinalPrice (calculado)
- Response: 200 OK o 404 Not Found

Logging de Requests
- Archivos en: logs/requests-YYYY-MM-DD.txt
- Formato: Method, Path, Duration (ms), StatusCode

Cache de Estados
- Diccionario Status/StatusName cacheado por 5 minutos
- Status: 0 = "Inactive", 1 = "Active"
- Implementacion: IMemoryCache

Descuentos desde Servicio Externo
- Obtiene descuentos basados en ProductId mediante la interfaz `IDiscountService`.
- En la implementación actual el valor se **simula localmente** (productoId % 20) para permitir ejecución offline.
  Puedes cambiar `DiscountService` para llamar a un API real (por ejemplo un endpoint de mockapi.io) si lo deseas.
- Calcula: FinalPrice = Price * (100 - Discount) / 100

Persistencia Local
- Base de datos: SQLite (productos.db)
- ORM: Entity Framework Core
- Campos: ProductId, Name, Status, Stock, Description, Price, CreatedAt, UpdatedAt

## HTTP Status Codes

201 Created: POST exitoso
400 Bad Request: Validacion fallida
200 OK: GET con exito, PUT con exito
404 Not Found: Producto no encontrado
500 Internal Server Error: Error del servidor

## Como Levantar el Proyecto

Requisitos Previos
- SDK de .NET 10.0 instalado
- Visual Studio 2022 o VS Code

Paso 1: Restaurar Dependencias
```
dotnet restore
```

Paso 2: Compilar
```
dotnet build
```

Paso 3: Ejecutar
```
cd src\Presentation\ProductoAPI.Presentation
dotnet run
```

Paso 4: Acceder a Swagger
```
https://localhost:5001/swagger
```

## Ejecutar Tests

```
dotnet test src\Tests\ProductoAPI.Tests
```

## Campos del Producto

ProductId - Identificador unico (int)
Name - Nombre del producto (string, max 200)
Status - Estado (0=Inactivo, 1=Activo)
Stock - Cantidad en inventario (int)
Description - Descripcion (string, max 1000)
Price - Precio original (decimal)
Discount - Porcentaje de descuento (0-100)
FinalPrice - Precio calculado = Price * (100 - Discount) / 100

## Ejemplos de Uso

Crear Producto
```
POST /api/v1/productos
Content-Type: application/json

{
  "name": "Laptop HP",
  "status": 1,
  "stock": 50,
  "description": "Laptop de alto desempeño",
  "price": 1200.00
}
```

Response (201):
```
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

Obtener Producto
```
GET /api/v1/productos/1
```

Actualizar Producto
```
PUT /api/v1/productos/1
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

## Dependencias Principales

MediatR 12.1.1 - Mediator Pattern
FluentValidation 11.9.1 - Validacion fluida
Microsoft.EntityFrameworkCore 10.0.0 - ORM
Microsoft.EntityFrameworkCore.Sqlite 10.0.0 - Proveedor SQLite
Serilog 4.0.1 - Logging
Swashbuckle.AspNetCore 6.4.0 - Swagger
xUnit 2.9.3 - Testing
Moq 4.18.4 - Mocking
FluentAssertions 6.12.0 - Assertions

## Estructura de Capas

Domain
- Entities: Producto.cs
- Interfaces: IProductoRepository.cs, IProductoStatusCache.cs, IDiscountService.cs

Application
- Commands: CreateProductoCommand.cs, UpdateProductoCommand.cs
- Queries: GetProductoByIdQuery.cs
- Handlers: Handlers para cada comando y query
- DTOs: Request y Response DTOs
- Validators: Validadores para requests

Infrastructure
- Data: ProductoDbContext.cs (Entity Framework)
- Repositories: ProductoRepository.cs
- Services: ProductoStatusCacheService.cs, DiscountService.cs
- Logging: RequestLoggingService.cs

Presentation
- Controllers: ProductosController.cs
- Middleware: RequestLoggingMiddleware.cs
- Program.cs: Configuracion e inyeccion de dependencias

Tests
- Handlers: Tests para CreateProductoCommandHandler, GetProductoByIdQueryHandler

## Notas de Implementacion

Clean Code
- Nombres significativos en clases, metodos y variables
- Funciones pequenas con una unica responsabilidad
- XML documentation para metodos publicos
- Manejo estructurado de errores
- DRY (Don't Repeat Yourself)

SOLID
- Single Responsibility: Cada clase una responsabilidad
- Open/Closed: Extension sin modificacion
- Liskov Substitution: Intercambiabilidad via interfaces
- Interface Segregation: Interfaces pequenas
- Dependency Inversion: Dependencia en abstracciones

TDD
- Tests unitarios con xUnit
- Mocking con Moq
- Casos de exito y error cubiertos
