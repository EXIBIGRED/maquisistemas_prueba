# SETUP_GITHUB.md

## Cómo Subir el Proyecto a GitHub

### Paso 1: Crear un Repositorio en GitHub
1. Ir a https://github.com/new
2. Crear un nuevo repositorio llamado `ProductoAPI`
3. Elegir "Public" para que sea público
4. **No** inicializar con README (ya lo tenemos)
5. Click en "Create repository"

### Paso 2: Agregar Remote y Push
Ejecutar en PowerShell desde la carpeta del proyecto:

```powershell
# Reemplazar <USERNAME> con tu usuario de GitHub
git remote add origin https://github.com/<USERNAME>/ProductoAPI.git
git branch -M main
git push -u origin main
```

### Paso 3: Configuración de Git Local (Primera vez)
Si es la primera vez usando git en esta máquina:

```powershell
git config --global user.name "Tu Nombre"
git config --global user.email "tu.email@ejemplo.com"
```

### Paso 4: Agregar Archivos y Hacer Commits

Los archivos ya están en git con el commit inicial. Para futuras modificaciones:

```powershell
# Ver archivos modificados
git status

# Agregar todos los cambios
git add .

# Crear commit
git commit -m "Descripción de los cambios"

# Enviar a GitHub
git push
```

## Alternativa: Usando GitHub Desktop

1. Descargar GitHub Desktop desde https://desktop.github.com/
2. Abrir la carpeta del proyecto
3. Hacer click en "Publish repository"
4. Elegir "Public"
5. Click en "Publish"

## Archivos Incluidos

- ✅ README.md - Documentación completa
- ✅ .gitignore - Configuración de git
- ✅ ProductoAPI.sln - Solución
- ✅ Todos los proyectos y código fuente
- ✅ Tests unitarios
- ✅ Configuración de Serilog para logging

## Después de Subir a GitHub

1. Ir a https://github.com/<USERNAME>/ProductoAPI
2. Personalizar la descripción del repositorio
3. Agregar topics (etiquetas): `csharp`, `dotnet`, `api`, `rest-api`, `architecture`
4. Habilitar "Discussions" (opcional)
5. Configurar Github Actions (CI/CD opcional)

---

¡Proyecto listo para ser compartido! 🚀
