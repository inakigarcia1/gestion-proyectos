# Sistema de Gestión de Proyectos - API Backend

API REST desarrollada en .NET 8 para el sistema de gestión de proyectos.

## Estructura del Proyecto

El proyecto está organizado en 3 capas:

- **ProjectManagement.Domain**: Entidades, DbContext e interfaces de repositorio
- **ProjectManagement.Application**: DTOs, servicios de aplicación, mappers y repositorios
- **ProjectManagement.API**: Controllers, configuración de la API y Program.cs

## Requisitos

- .NET 8 SDK
- PostgreSQL 12 o superior

## Configuración

1. Configurar la cadena de conexión en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ProjectManagementDb;Username=postgres;Password=postgres"
  }
}
```

2. Crear la base de datos PostgreSQL (el sistema creará las tablas automáticamente al iniciar)

## Ejecutar el Proyecto

1. Restaurar paquetes NuGet:
```bash
dotnet restore
```

2. Ejecutar la aplicación:
```bash
cd src/ProjectManagement.API
dotnet run
```

3. La API estará disponible en:
   - HTTP: http://localhost:5000
   - HTTPS: https://localhost:5001
   - Swagger UI: https://localhost:5001/swagger

## Endpoints Disponibles

### Proyectos
- `GET /api/projects` - Obtener todos los proyectos
- `GET /api/projects/{id}` - Obtener proyecto por ID
- `POST /api/projects` - Crear proyecto (o buscar por ID si se envía un Guid)
- `PUT /api/projects/{id}` - Actualizar proyecto
- `DELETE /api/projects/{id}` - Eliminar proyecto

### Tareas
- `GET /api/tasks` - Obtener todas las tareas
- `POST /api/tasks` - Crear tarea con asignaciones
- `PUT /api/tasks/{id}` - Actualizar tarea con asignaciones
- `DELETE /api/tasks/{id}` - Eliminar tarea

### Recursos
- `GET /api/resources` - Obtener todos los recursos
- `POST /api/resources` - Crear recurso
- `PUT /api/resources/{id}` - Actualizar recurso
- `DELETE /api/resources/{id}` - Eliminar recurso

### Equipo
- `GET /api/team` - Obtener todos los miembros del equipo
- `POST /api/team` - Crear miembro del equipo
- `PUT /api/team/{id}` - Actualizar miembro del equipo
- `DELETE /api/team/{id}` - Eliminar miembro del equipo

### Asignaciones
- `GET /api/assignments` - Obtener todas las asignaciones de recursos

### Autenticación
- `POST /api/login` - Login con email y password

## Validaciones Implementadas

- RN-01: Porcentaje de avance entre 0 y 100
- RN-02: Si avance = 100%, estado cambia a "completed"
- RN-03: Presupuesto total >= suma de presupuestos asignados
- RN-04: No se pueden modificar proyectos/tareas cerrados
- RN-05: Fechas de tarea dentro del rango del proyecto
- RN-06: Recursos no pueden superar total_hours
- RN-07: Alerta cuando se sobreasigna un recurso

## Tecnologías Utilizadas

- .NET 8
- Entity Framework Core 8
- PostgreSQL (Npgsql)
- AutoMapper
- FluentValidation (preparado para uso futuro)

