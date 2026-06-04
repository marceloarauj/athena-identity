# Athena Identity

Microsserviço de identidade e autenticação da plataforma Athena Students Union.

## Visão geral

Responsável por registrar usuários, autenticar credenciais via Keycloak e emitir tokens JWT enriquecidos com claims de permissão por instituição. É o ponto central de controle de acesso de toda a plataforma.

## Funcionalidades

- **Registro e autenticação** de usuários via Keycloak como credential store
- **Emissão de JWT** com claims customizados de permissão no formato `permission:{recurso}:{ação}`
- **Gerenciamento de roles** — criação, atribuição e revogação de perfis de acesso
- **Permissões por instituição** — cada usuário pode ter permissões distintas em cada tenant
- **Registro administrativo** — fluxo separado para criação de usuários administradores

## Stack

| Camada | Tecnologia |
|---|---|
| Framework | ASP.NET Core 10 |
| Banco de dados | PostgreSQL (porta 5432) |
| Identity provider | Keycloak |
| Autenticação | JWT Bearer |
| ORM | EF Core 10 |
| Arquitetura | Clean Architecture + CQRS (Mediator customizado) |

## Estrutura

```
Identity/                      # Controllers, Program.cs
Identity.Application/          # Commands, Queries, Handlers, DTOs
Identity.Domain/               # Entidades User, Role
Identity.Infrastructure/       # DbContext, repositórios, integração Keycloak
Identity.Tests/                # Testes de integração (xUnit)
```

## Schemas PostgreSQL

| Schema | Conteúdo |
|---|---|
| `security` | Usuários e roles |
| `institution` | Associação usuário ↔ instituição |

## Configuração necessária

Preencha os valores em `appsettings.json` antes de executar:

```json
{
  "KeyCloak": {
    "ClientSecret": "YOUR_KEYCLOAK_CLIENT_SECRET",
    "ClientSecretPublic": "YOUR_KEYCLOAK_CLIENT_SECRET_PUBLIC"
  },
  "Identity": {
    "Key": "YOUR_JWT_SIGNING_KEY_MIN_32_CHARS"
  }
}
```

## Repositórios relacionados

| Serviço | Repositório |
|---|---|
| Frontend | [athena-students-union-front](https://github.com/marceloarauj/athena-students-union-front) |
| Escola / Turmas | [athena-institution-service](https://github.com/marceloarauj/athena-institution-service) |
| Biblioteca compartilhada | [AthenaUnionLibrary](https://github.com/marceloarauj/AthenaUnionLibrary) |
