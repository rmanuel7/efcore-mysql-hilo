# MySQL.EntityFrameworkCore.HiLo

[![NuGet Version](https://img.shields.io/nuget/v/RManuel.MySQL.EntityFrameworkCore.HiLo.svg)](https://www.nuget.org/packages/RManuel.MySQL.EntityFrameworkCore.HiLo/)
[![Build Status](https://github.com/rmanuel7/efcore-mysql-hilo/actions/workflows/build.yml/badge.svg)](https://github.com/rmanuel7/efcore-mysql-hilo/actions)
[![License](https://img.shields.io/github/license/rmanuel7/efcore-mysql-hilo.svg)](LICENSE)


`MySQL.EntityFrameworkCore.HiLo` es una extensión para **Entity Framework Core** que permite usar un generador de claves **HiLo** (High/Low pattern) emulado con una tabla en **MySQL**.

Este enfoque mejora el rendimiento al generar IDs de manera **cliente-side** sin necesidad de consultar el servidor por cada inserción, y al mismo tiempo garantiza unicidad a nivel de base de datos.

---

## Instalación

```bash
dotnet add RManuel.MySQL.EntityFrameworkCore.HiLo
```

---

## Configuración

En tu `DbContext`, configura tus entidades para que usen HiLo:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Debe llamarse primero a modelBuilder.UseMySqlHiLo()
    modelBuilder.UseMySqlHiLo(new HiLoOptions
    {
        BlockSize = 10,
        TableName = "HiLo"
    });

    // Configura Order con HiLo
    modelBuilder.Entity<Order>(b =>
    {
        b.UseMySqlHiLoId(blockSize: 20);
    });

    // Configura Customer con HiLo
    modelBuilder.Entity<Customer>(b =>
    {
        b.UseMySqlHiLoId(blockSize: 50);
    });
}
```

La tabla `HiLo` será creada automáticamente en la primera migración.

---

## Caso de uso

Imagina que tienes un sistema de **pedidos** y **clientes**:

```csharp
public class Order
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Customer
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
}
```

Si usas `Identity` en MySQL, cada inserción requiere un roundtrip al servidor.
Con `RManuel.MySQL.EntityFrameworkCore.HiLo`:

* El **cliente** obtiene un rango de IDs desde la tabla `HiLo`.
* EF Core asigna IDs localmente hasta que se agota el bloque.
* Al agotarse, se solicita un nuevo rango con una transacción segura.

Esto es ideal en escenarios de **alta concurrencia** o cuando se usan **réplicas** de MySQL en Docker/Kubernetes, ya que evita colisiones de identidad.

---

## Migraciones

Genera la migración inicial:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Esto crea la tabla `HiLo` automáticamente junto con tus entidades.

---

## Licencia

MIT © 2025
