@echo off
dotnet ef database update ^
  --project Identity.Infrastructure\Identity.Infrastructure.csproj ^
  --startup-project Identity.Infrastructure\Identity.Infrastructure.csproj