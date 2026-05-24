# Architecture

PBX Manager follows a Clean Architecture layout:

- Domain: core PBX entities.
- Application: DTOs, validation, abstractions, mapping, CQRS/MediatR registration.
- Persistence: EF Core DbContext, repositories, Unit of Work, MSSQL setup.
- Infrastructure: JWT, password hashing, FreeSWITCH ESL command/event services.
- API: REST endpoints, Swagger, SignalR hub, Hangfire, middleware.
- WebUI: MVC dashboard for the first MVP.

Recordings are stored on disk under `/recordings/YYYY/MM/DD/`. MSSQL keeps metadata only.
