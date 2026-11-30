# JobTracker

Aplicación web full stack para llevar el seguimiento de candidaturas de empleo: añadir, filtrar por estado, actualizar y borrar. Nació de una necesidad real: organizar mi propia búsqueda de trabajo como desarrollador junior.

![Captura de JobTracker](docs/captura.png)

## Tecnologías

- **Frontend:** Angular, TypeScript, signals y formularios reactivos
- **Backend:** ASP.NET Core (C#), API REST con controladores
- **Base de datos:** PostgreSQL con Entity Framework Core y migraciones
- **Control de versiones:** Git y GitHub

## Qué hace

- Lista las candidaturas con su empresa, puesto, fecha y notas.
- Permite crear, editar el estado y borrar candidaturas.
- Filtra por estado (pendiente, enviada, entrevista, rechazada y oferta) y muestra un contador de cada uno.
- Valida el formulario y avisa si no se puede conectar con la API.

## Estructura

```
jobtracker/
├── backend/JobTracker.Api   # API REST en ASP.NET Core
├── frontend                 # Aplicación Angular
└── docs                     # Capturas
```

## API

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/JobApplications` | Lista todas las candidaturas |
| GET | `/api/JobApplications/{id}` | Devuelve una candidatura |
| POST | `/api/JobApplications` | Crea una candidatura |
| PUT | `/api/JobApplications/{id}` | Actualiza una candidatura |
| DELETE | `/api/JobApplications/{id}` | Borra una candidatura |

## Cómo ejecutarlo

### Requisitos

- .NET SDK 10
- Node.js (LTS) y Angular CLI
- PostgreSQL

### 1. Base de datos

Crea una base de datos llamada `jobtracker` en PostgreSQL.

### 2. Backend

```bash
cd backend/JobTracker.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=jobtracker;Username=postgres;Password=TU_CONTRASEÑA"
dotnet ef database update
dotnet run
```

La API queda en `http://localhost:5287`.

### 3. Frontend

```bash
cd frontend
npm install
ng serve
```

Abre `http://localhost:4200`.

## Próximos pasos

- Pruebas unitarias y de integración
- Ejecutarlo todo con Docker Compose
- Autenticación de usuarios
- Despliegue en la nube

## Autor

Jesús Obispo Vivancos · [LinkedIn](https://www.linkedin.com/in/jesusobispo) · [GitHub](https://github.com/jesusobispo2005-cmd)