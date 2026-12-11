# JobTracker

[![CI](https://github.com/jesusobispo2005-cmd/jobtracker/actions/workflows/ci.yml/badge.svg)](https://github.com/jesusobispo2005-cmd/jobtracker/actions/workflows/ci.yml)

Aplicación web full stack para llevar el seguimiento de candidaturas de empleo: añadir, filtrar por estado, actualizar y borrar. Nació de una necesidad real: organizar mi propia búsqueda de trabajo como desarrollador junior.

![Captura de JobTracker](docs/captura.png)

## Tecnologías

- **Frontend:** Angular, TypeScript, signals y formularios reactivos
- **Backend:** ASP.NET Core (C#), API REST con controladores
- **Base de datos:** PostgreSQL con Entity Framework Core y migraciones
- **Pruebas:** xUnit, pruebas de integración de la API con base de datos en memoria
- **Contenedores:** Docker y Docker Compose
- **Integración continua:** GitHub Actions (ejecuta las pruebas y compila el frontend en cada subida)
- **Control de versiones:** Git y GitHub

## Qué hace

- Lista las candidaturas con su empresa, puesto, fecha y notas.
- Permite crear, editar el estado y borrar candidaturas.
- Filtra por estado (pendiente, enviada, entrevista, rechazada y oferta) y muestra un contador de cada uno.
- Valida el formulario y avisa si no se puede conectar con la API.

## Estructura

```
jobtracker/
├── .github/workflows          # Integración continua (GitHub Actions)
├── backend/
│   ├── JobTracker.Api         # API REST en ASP.NET Core
│   └── JobTracker.Api.Tests   # Pruebas de integración (xUnit)
├── frontend                   # Aplicación Angular
├── docs                       # Capturas
└── docker-compose.yml         # Base de datos + API + frontend
```

## Cómo ejecutarlo con Docker (recomendado)

Solo necesitas [Docker Desktop](https://www.docker.com/products/docker-desktop/).

1. Copia el archivo de ejemplo y pon una contraseña para la base de datos:

```bash
cp .env.example .env
```

En Windows (PowerShell): `Copy-Item .env.example .env`. Después edita `.env` y cambia el valor de `POSTGRES_PASSWORD`.

2. Arranca todo:

```bash
docker compose up --build
```

3. Abre `http://localhost:4200`. La API queda en `http://localhost:5287`.

Las tablas de la base de datos se crean solas al arrancar la API. Para parar: `docker compose down`.

## Cómo ejecutarlo sin Docker

### Requisitos

- .NET SDK 10
- Node.js (LTS) y Angular CLI
- PostgreSQL con una base de datos llamada `jobtracker`

### Backend

```bash
cd backend/JobTracker.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=jobtracker;Username=postgres;Password=TU_CONTRASEÑA"
dotnet run
```

La API queda en `http://localhost:5287`.

### Frontend

```bash
cd frontend
npm install
ng serve
```

Abre `http://localhost:4200`.

## Pruebas

```bash
dotnet test backend/JobTracker.Api.Tests
```

Prueban la API completa: listar, crear con validación, actualizar el estado, borrar y errores 404, usando una base de datos en memoria. Se ejecutan también automáticamente en GitHub Actions en cada subida.

## API

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/JobApplications` | Lista todas las candidaturas |
| GET | `/api/JobApplications/{id}` | Devuelve una candidatura |
| POST | `/api/JobApplications` | Crea una candidatura |
| PUT | `/api/JobApplications/{id}` | Actualiza una candidatura |
| DELETE | `/api/JobApplications/{id}` | Borra una candidatura |

## Próximos pasos

- Pruebas del frontend
- Autenticación de usuarios
- Despliegue en la nube

## Autor

Jesús Obispo Vivancos · [LinkedIn](https://www.linkedin.com/in/jesusobispo) · [GitHub](https://github.com/jesusobispo2005-cmd)