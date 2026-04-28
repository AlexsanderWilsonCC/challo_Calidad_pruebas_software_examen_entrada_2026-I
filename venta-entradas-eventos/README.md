# Aplicación Web de Venta de Entradas a Eventos

## Descripción del proyecto
Plataforma web para compra y gestión de entradas de conciertos, teatro, deportes y conferencias.

## Tecnologías usadas
- Backend: .NET 8 Web API
- Frontend: React + Vite
- Base de datos: SQL Server
- ORM: Entity Framework Core
- Auth: JWT
- Infraestructura: Terraform (Azure)
- CI/CD: GitHub Actions
- Pruebas: xUnit + Vitest
- Documentación: README + GitHub Pages (`docs/`)

## Arquitectura
Se aplicó **Clean Architecture** con separación por capas:
- `EventTicket.Domain`: entidades del negocio.
- `EventTicket.Application`: casos de uso, interfaces y servicios.
- `EventTicket.Infrastructure`: EF Core, SQL Server y repositorios.
- `EventTicket.API`: controladores HTTP, JWT y composición.

## Funcionalidades
1. **Autenticación**: registro, login y roles ADMIN/ORGANIZER/USER.
2. **Eventos**: CRUD, búsqueda por nombre, filtros por fecha/categoría/ubicación.
3. **Entradas**: compra, asiento opcional, QR, descarga PDF.
4. **Reportes**: ventas y asistencia.

## Endpoints
### Auth
- `POST /auth/register`
- `POST /auth/login`

### Events
- `POST /events`
- `GET /events`
- `GET /events/{id}`
- `PUT /events/{id}`
- `DELETE /events/{id}`

### Tickets
- `POST /tickets`
- `GET /tickets/user/{userId}`
- `GET /tickets/{id}/download`

### Reports
- `POST /reports/sales`
- `POST /reports/attendance`

## Principios SOLID aplicados
- **S (Single Responsibility)**: cada proyecto/capa tiene una única responsabilidad y cada servicio encapsula un caso de uso.
- **O (Open/Closed)**: servicios dependen de interfaces (`IUserRepository`, `IEventRepository`, etc.), permitiendo extensión sin modificar consumidores.
- **L (Liskov Substitution)**: repositorios concretos sustituyen contratos sin alterar comportamiento esperado.
- **I (Interface Segregation)**: interfaces pequeñas por agregado/servicio.
- **D (Dependency Inversion)**: API depende de abstracciones de Application, e Infrastructure implementa detalles.

## Migraciones y datos iniciales
- Migración base creada en `EventTicket.Infrastructure/Persistence/Migrations`.
- Seed inicial en `AppDbContext` para roles y categorías.

## Ejecución local
### Backend
```bash
cd backend
# restaurar paquetes
dotnet restore EventTicket.sln
# aplicar migraciones (si tienes dotnet-ef)
dotnet ef database update --project EventTicket.Infrastructure --startup-project EventTicket.API
# ejecutar API
dotnet run --project EventTicket.API
```

### Frontend
```bash
cd frontend
npm install
npm run dev
```

## Despliegue
1. Crear repositorio en GitHub y subir este contenido.
2. Configurar secrets de Azure/Terraform y despliegue en GitHub Actions.
3. Ejecutar workflows:
   - `infra.yml`
   - `infra_diagram.yml`
   - `class_diagram.yml`
   - `publish_doc.yml`
   - `deploy_app.yml`
   - `release.yml`

## URL de la aplicación desplegada
- Backend: `https://<app_name>-api.azurewebsites.net`
- Frontend: configurar según proveedor (GitHub Pages/Azure Static Web Apps)

## URL del repositorio GitHub
- `https://github.com/<tu-usuario>/venta-entradas-eventos`
