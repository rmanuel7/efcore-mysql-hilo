using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Generators;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Metadata;

namespace RManuel.MySQL.EntityFrameworkCore.HiLo.Extensions
{
    public static class ModelBuilderExtensions
    {
        private static string? _hiLoTableName;
        private static int _defaultBlockSize;

        /// <summary>
        /// Configura el <see cref="ModelBuilder"/> para habilitar el patrón HiLo en MySQL.
        /// </summary>
        /// <param name="modelBuilder">Instancia de <see cref="ModelBuilder"/> usada en <c>OnModelCreating</c>.</param>
        /// <param name="options">Opciones de configuración de <see cref="HiLoOptions"/>. Permite personalizar el nombre de la tabla HiLo (por defecto <c>__HiLo</c>).</param>
        /// <returns>El mismo <see cref="ModelBuilder"/> para permitir llamadas encadenadas.</returns>
        /// <remarks>
        /// Este método registra una entidad shadow llamada <c>__HiLo</c> (o el nombre configurado),
        /// que contiene la información necesaria para gestionar secuencias HiLo en MySQL.
        /// </remarks>
        public static ModelBuilder UseMySqlHiLo(
            this ModelBuilder modelBuilder,
            HiLoOptions? options = null)
        {
            options ??= new HiLoOptions();
            _hiLoTableName = options.TableName;
            _defaultBlockSize = options.BlockSize;

            // Registrar tabla HiLo como entidad shadow
            modelBuilder.SharedTypeEntity<Dictionary<string, object>>("__HiLo", b =>
            {
                b.ToTable(name: _hiLoTableName);

                b.Property<string>("EntityName")
                    .HasMaxLength(75)
                    .IsRequired();

                b.Property<int>("NextHi")
                    .IsRequired();

                b.HasKey("EntityName");
            });

            return modelBuilder;
        }

        /// <summary>
        /// Configura una entidad para usar IDs generados mediante el patrón HiLo en MySQL.
        /// </summary>
        /// <typeparam name="TEntity">Tipo de la entidad que se va a configurar.</typeparam>
        /// <param name="builder">Instancia de <see cref="EntityTypeBuilder{TEntity}"/> de la entidad.</param>
        /// <param name="tableName">Nombre de la tabla HiLo que se usará como origen de IDs (por defecto <c>__HiLo</c>).</param>
        /// <param name="blockSize">Tamaño del bloque de IDs que se reservan en cada asignación (por defecto 10).</param>
        /// <returns>El mismo <see cref="EntityTypeBuilder{TEntity}"/> para permitir llamadas encadenadas.</returns>
        /// <remarks>
        /// Este método agrega una propiedad <c>Id</c> de tipo <see cref="long"/> configurada como 
        /// autogenerada mediante <see cref="HiLoValueGenerator"/>. 
        /// Además, elimina la anotación <c>MySQL:ValueGenerationStrategy</c> para evitar el uso
        /// de <c>AUTO_INCREMENT</c> en MySQL.
        /// </remarks>
        public static EntityTypeBuilder<TEntity> UseMySqlHiLoId<TEntity>(
            this EntityTypeBuilder<TEntity> builder,
            int? blockSize = null)
            where TEntity : class
        {
            if (_hiLoTableName is null)
                throw new InvalidOperationException(
                    "Debe llamarse primero a modelBuilder.UseMySqlHiLo() en OnModelCreating.");

            var entityName = typeof(TEntity).Name;

            var idProperty = builder.Metadata.FindProperty("Id");
            if (idProperty == null)
                throw new InvalidOperationException($"La entidad {entityName} no tiene una propiedad 'Id'.");

            if (idProperty.ClrType == typeof(long))
            {
                builder.Property<long>("Id")
                    .ValueGeneratedOnAdd()
                    .HasValueGenerator((_, __) =>
                        new HiLoValueGenerator<long>(entityName, _hiLoTableName, blockSize ?? _defaultBlockSize));
            }
            else if (idProperty.ClrType == typeof(int))
            {
                builder.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasValueGenerator((_, __) =>
                        new HiLoValueGenerator<int>(entityName, _hiLoTableName, blockSize ?? _defaultBlockSize));
            }
            else
            {
                throw new NotSupportedException($"El tipo {idProperty.ClrType.Name} no está soportado para HiLo. Use 'int' o 'long'.");
            }

            // Evitar que MySQL use Identity
            builder.Metadata.RemoveAnnotation("MySQL:ValueGenerationStrategy");

            return builder;
        }
    }
}
