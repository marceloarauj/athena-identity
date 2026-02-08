Credenciais 

athena-union-adm
abc123

Executando o .cmd: ./add-migration.cmd CreateLastTables
update do banco: ./update-database.cmd


Identity.Domain
 ├─ Entities
 ├─ ValueObjects
 ├─ Enums

Identity.Application
 ├─ Interfaces
 │   ├─ Repositories
 │   ├─ Services
 ├─ DTOs
 ├─ Commands / Queries
 ├─ Handlers (MediatR)
 ├─ Mapping (AutoMapper profiles)

Identity.Infrastructure
 ├─ Persistence
 │   ├─ DbContext
 │   ├─ Repositories
 │   ├─ Migrations
 ├─ Services
 │   ├─ External APIs
 │   ├─ HTTP clients

Identity.API
 ├─ Controllers
 ├─ DependencyInjection