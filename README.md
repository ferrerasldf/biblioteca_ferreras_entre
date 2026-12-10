# Biblioteca Ferreras — API

API en .NET para una librería con operaciones CRUD sobre **Autores**, **Libros** y **Préstamos**.

> Estado: en construcción. Este README se completa en el bloque 3 de la evaluación.

## Requisitos

- .NET SDK 10.0
- PostgreSQL 18

## Cómo ejecutarlo

```bash
# 1. Crear la base de datos (una sola vez)
psql -U postgres -c "CREATE DATABASE biblioteca_ferreras;"

# 2. Aplicar migraciones
dotnet ef database update

# 3. Levantar la API
dotnet run
```

Swagger queda en `https://localhost:5001/swagger`.

## Estructura

| Proyecto | Qué lleva |
|---|---|
| `BibliotecaFerreras.API` | Controllers, DTOs, JWT, Swagger |
| `BibliotecaFerreras.Application` | Servicios y validaciones |
| `BibliotecaFerreras.Domain` | Entidades + interfaces (`IBaseRepository<T>`) |
| `BibliotecaFerreras.Infrastructure` | EF Core, DbContext, migraciones, repositorios |
| `BibliotecaFerreras.Tests` | Pruebas xUnit |
