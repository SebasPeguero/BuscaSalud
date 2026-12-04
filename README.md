# BuscaSalud — Versión 1.0 (MVP)

> **Tu clínica y médico ideal, cerca de ti.**  
> Plataforma web responsiva (*mobile-first*) de localización geolocalizada de médicos especialistas y centros de salud, iniciando su operación piloto en **San Pedro de Macorís, República Dominicana**, con arquitectura desacoplada preparada para escalar a nivel nacional y aplicaciones móviles.

---

## Arquitectura de la Solución

```text
BuscaSalud/
├── .github/workflows/                      # Guardrails de CI y validación de PRs
├── Source/
│   ├── Core/
│   │   ├── BuscaSalud.Core.Domain/         # Entidades, Enums, Excepciones y Contratos de Dominio (0 dependencias)
│   │   └── BuscaSalud.Core.Application/    # Casos de uso, DTOs, Servicios y Validadores
│   ├── Infrastructure/
│   │   ├── BuscaSalud.Infrastructure.Persistence/ # PostgreSQL + PostGIS, EF Core y Repositorios
│   │   ├── BuscaSalud.Infrastructure.Identity/    # ASP.NET Core Identity + JWT + Roles
│   │   └── BuscaSalud.Infrastructure.Shared/      # Almacenamiento multimedia (Cloudinary/R2), Correo y Servicios externos
│   ├── IOC/
│   │   └── BuscaSalud.IOC/                 # Registro centralizado de Inyección de Dependencias
│   ├── Presentation/
│   │   └── BuscaSalud.Presentation.WebApi/ # API REST (.NET 9, OpenAPI + Scalar, ProblemDetails, Rate Limiting)
│   └── Tests/
│       ├── BuscaSalud.Unit.Tests/          # Pruebas unitarias (Domain + Application)
│       ├── BuscaSalud.Integration.Tests/   # Pruebas de integración (API + Persistencia/Identity)
│       └── BuscaSalud.Performance.Tests/   # Pruebas de rendimiento y consultas geoespaciales
├── frontend/                               # Aplicación Web React 19 + TypeScript + Vite + Tailwind CSS v4
├── BuscaSalud.sln
└── Directory.Build.props
```

---

## Reglas de Ramas (GitFlow)

* **`main`**: Solo recibe versiones terminadas y verificadas mediante Pull Request desde `development`.
* **`development`**: Rama principal de integración continua de desarrollo; todas las ramas de funcionalidades nacen de aquí.
* **`feature/*`**: Ramas de trabajo por módulo/funcionalidad hacia `development` (bloqueados PRs entre features).

---

> **Aviso Legal:** La información exhibida en BuscaSalud tiene fines estrictamente informativos y de orientación logística. No sustituye bajo ninguna circunstancia una evaluación, diagnóstico ni prescripción médica profesional. Ante cualquier síntoma grave o situación de emergencia, llame de inmediato al **911**.
