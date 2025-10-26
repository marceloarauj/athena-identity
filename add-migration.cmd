@echo off
dotnet ef migrations add %1 --project Identity.Infrastructure --startup-project Identity.Infrastructure