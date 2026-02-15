# 🗄️ DotNet Task Manager API

[![.NET 10](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/aspnet/core/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)

Una API moderna, robusta y escalable para la gestión de tareas y usuarios, construida con las últimas tecnologías de **.NET 10** y diseñada bajo principios de arquitectura limpia.

## ✨ Características

- ⚡ **Runtime .NET 10**: Aprovecha las últimas mejoras de rendimiento y características del lenguaje C# 13/14.
- 🏗️ **Arquitectura por Capas**: Organización clara de responsabilidades mediante Controladores, Servicios y DTOs.
- 🔐 **Seguridad**: Sistema de autenticación básica (`Basic Auth`) implementado mediante middleware personalizado.
- 📊 **Persistencia de Datos**: PostgreSQL gestionado con Entity Framework Core y sistema de migraciones.
- 📝 **Documentación de Vanguardia**: 
  - **Scalar**: Interfaz moderna y elegante para pruebas de API.
  - **Swagger/OpenAPI**: Estándar de la industria para documentación interactiva.
- 🛡️ **Robustez**: Implementación del patrón `Result` para un manejo de errores consistente y descriptivo.
- 🧪 **Calidad de Código**: Suite de pruebas unitarias con xUnit y Moq para servicios y controladores.

## 🛠️ Stack Tecnológico

- **Core**: [.NET 10 (ASP.NET Core)](https://dotnet.microsoft.com/)
- **Base de Datos**: [PostgreSQL](https://www.postgresql.org/)
- **ORM**: [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- **Documentación**: [Scalar](https://scalar.com/) & [Swagger](https://swagger.io/)
- **Middleware**: Logging y Autenticación personalizados.
- **Testing**: [xUnit](https://xunit.net/) & [Moq](https://github.com/devlooped/moq)

## 🚀 Instalación y Uso

### 1. Clonar el repositorio
```bash
git clone https://github.com/tu-usuario/dotnet-task-manager-api.git
cd dotnet-task-manager-api
```

### 2. Configuración
Crea un archivo `.env` basado en `.env.example` o configura el `appsettings.json`:
- ConnectionStrings (PostgreSQL)
- Credenciales de BasicAuth

### 3. Base de Datos
Ejecuta las migraciones para preparar la base de datos:
```bash
dotnet ef database update
```

### 4. Iniciar la aplicación
```bash
# Ejecutar el proyecto
dotnet run
```

La API estará disponible en `https://localhost:5001` (o el puerto configurado). Puedes acceder a la documentación en:
- **Scalar**: `/scalar/v1`
- **Swagger**: `/swagger`

## 🔌 Endpoints Principales

- `POST /api/User` - Registro de nuevos usuarios.
- `GET /api/TaskItem` - Listado de todas las tareas.
- `POST /api/TaskItem` - Crear una nueva tarea.
- `PATCH /api/TaskItem/{id}` - Actualización parcial de una tarea.

---

Desarrollado con ❤️ usando **.NET 10**.
