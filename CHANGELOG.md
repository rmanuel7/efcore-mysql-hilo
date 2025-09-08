# Changelog

Todas las modificaciones notables de este proyecto se documentarán en este archivo.  
El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.0.0/)  
y este proyecto sigue [Semantic Versioning](https://semver.org/lang/es/).

---

## [Unreleased]

---

## [1.1.0] - 2025-09-08

### Características principales

* **HiLo genérico**: ahora es posible usar `HiLoValueGenerator<TKey>` con tipos de clave **`int` y `long`**.
* **Extensión `UseMySqlHiLoId`** actualizada para detectar automáticamente el tipo de `Id` y asignar el generador correcto.

### Notas de compatibilidad

* El tipo `Id` debe ser `int` o `long`. Otros tipos lanzarán `NotSupportedException`.
* Se mantiene compatibilidad con la configuración existente en entidades con `long`.

---

## [1.0.0] - 2025-09-08

### Características principales

* Implementación de **patrón HiLo para MySQL** usando una tabla compartida `__HiLo`.
* Extensión `modelBuilder.UseMySqlHiLo(tableName, blockSize)` para configurar globalmente el esquema de generación de IDs.
* Extensión `builder.UseMySqlHiLoId<TEntity>(blockSize)` para habilitar HiLo por entidad, reutilizando la tabla configurada globalmente.
* Soporte para definir un `blockSize` global y sobrescribirlo por entidad.
* Generación automática de la tabla `__HiLo` en las migraciones de EF Core.
* Compatible con EF Core 8.0.8 y MySQL EF 8.0.8.

### Detalles de implementación

* Una sola tabla `__HiLo` almacena los contadores, diferenciados por `EntityName`.
* Cada entidad obtiene un bloque de IDs único y los genera localmente en memoria hasta agotarlos.
* El generador evita el uso de `Identity` en MySQL para que la asignación de claves sea 100% cliente-side.
* Transacciones seguras garantizan atomicidad en concurrencia al asignar bloques de IDs.

### Beneficios

* Reduce roundtrips a la base de datos al insertar entidades con claves autogeneradas.
* Funciona en escenarios de alta concurrencia y despliegues con réplicas en Docker/Kubernetes.
* Compatible con patrones de DDD donde se necesita disponer del `Id` antes de persistir la entidad.

