# LAB10-Arquitectura

Sistema de ticketing/helpdesk con autenticación JWT, construido con ASP.NET Core y Clean Architecture sobre MySQL.

## Descripción

API REST para la gestión de tickets de soporte técnico. Permite el registro y autenticación de usuarios, creación y seguimiento de tickets con diferentes estados, y gestión de roles. Implementa una arquitectura limpia en capas con el patrón Repository + Unit of Work para separación de responsabilidades.

## Tecnologías

- **.NET 9** / ASP.NET Core Web API
- **Clean Architecture** (Domain, Application, Infrastructure, Api)
- **Entity Framework Core 9** con MySQL (Pomelo)
- **Autenticación JWT** (Bearer Token)
- **Repository + Unit of Work Pattern**
- **Swagger / OpenAPI** con seguridad Bearer

## Estructura del proyecto

```
LAB10-Arquitectura/
  Ticketera.Api/              -- Controladores, configuración de servicios
  Ticketera.Application/      -- DTOs, servicios de aplicación (TicketService, UserService)
  Ticketera.Domain/           -- Entidades (Ticket, User, Role, Response), interfaces
  Ticketera.Infrastructure/   -- DbContext, repositorios, UnitOfWork
```

### Entidades del dominio

| Entidad   | Descripción                                    |
|-----------|------------------------------------------------|
| User      | Usuario del sistema con username y contraseña  |
| Role      | Roles disponibles para asignar a usuarios      |
| UserRole  | Relación muchos a muchos entre User y Role     |
| Ticket    | Ticket de soporte con título, descripción y estado |
| Response  | Respuesta a un ticket asociada a un usuario    |

### Estados de ticket
- `abierto` - Ticket creado, pendiente de atención
- Otros estados gestionados desde la aplicación

## Instalación

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/MiguelAguir/LAB10-Arquitectura.git
   cd LAB10-Arquitectura
   ```

2. Configurar la cadena de conexión y JWT en `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ticketera;User=root;Password=..."
     },
     "Jwt": {
       "Key": "TuClaveSecretaDe32Caracteres1234567890",
       "Issuer": "TicketeraApi",
       "Audience": "TicketeraClient"
     }
   }
   ```

3. Ejecutar:
   ```bash
   dotnet run --project Ticketera.Api
   ```

## Endpoints

### Usuarios (sin autenticación para registro/login)

| Método | Ruta                    | Autenticación | Descripción                |
|--------|-------------------------|---------------|----------------------------|
| POST   | /api/users/register     | No            | Registrar nuevo usuario    |
| POST   | /api/users/login        | No            | Iniciar sesión (obtener JWT)|
| GET    | /api/users/{id}         | Sí            | Obtener usuario por ID     |

### Tickets (requieren autenticación)

| Método | Ruta                       | Descripción                    |
|--------|----------------------------|--------------------------------|
| POST   | /api/tickets               | Crear un nuevo ticket          |
| GET    | /api/tickets/{id}          | Obtener ticket por ID          |
| GET    | /api/tickets/user/{userId} | Listar tickets de un usuario   |

## Estado del proyecto

Completado. Funcionalidad base operativa con autenticación JWT y CRUD de tickets.
