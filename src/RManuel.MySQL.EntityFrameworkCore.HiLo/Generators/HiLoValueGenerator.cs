using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace RManuel.MySQL.EntityFrameworkCore.HiLo.Generators
{
    /// <summary>    
    /// Generador de valores basado en el patrón HiLo (High-Low) para claves primarias en MySQL cuando una entidad es agregada al contexto.
    /// </summary>
    internal class HiLoValueGenerator : ValueGenerator<long>
    {
        private readonly string _entityName;
        private readonly string _tableName;
        private readonly int _blockSize;
        private long _currentHi;
        private int _currentLo;

        public HiLoValueGenerator(string entityName, string tableName, int blockSize)
        {
            _entityName = entityName;
            _tableName = tableName;
            _blockSize = blockSize;
            _currentLo = blockSize; // forzar inicialización en la primera llamada
        }

        /// <inheritdoc/>
        public override bool GeneratesTemporaryValues => false;

        /// <inheritdoc/>
        public override long Next(EntityEntry entry)
        {
            var context = entry.Context;
            if (_currentLo >= _blockSize)
            {
                // Si agregas Orders y la tabla HiLo está vacía → se insertará
                // automáticamente ('Order', 1) y devolverá nextHi = 0.
                _currentHi = GetNextHi(context, _entityName);
                _currentLo = 0;
            }
            // Los primeros 10 IDs saldrán de ese bloque.
            // Cuando se agote → pedirá otro bloque
            return (_currentHi * _blockSize + _currentLo++) + 1;
        }

        private long GetNextHi(DbContext context, string entityName)
        {
            // Usar transacción para seguridad
            using var transaction = context.Database.BeginTransaction();

            // Intentar update
            var rows = context.Database.ExecuteSql(
                FormattableStringFactory.Create(
                    $"UPDATE `{_tableName}` SET NextHi = NextHi + 1 WHERE EntityName = @p0",
                    entityName));

            long nextHi;

            if (rows == 0)
            {
                // No existía fila → insertar
                context.Database.ExecuteSql(
                    FormattableStringFactory.Create(
                        $"INSERT INTO `{_tableName}` (EntityName, NextHi) VALUES (@p0, 1)",
                        entityName
                    ));

                nextHi = 0; // primer bloque → 0 * blockSize
            }
            else
            {
                // Recuperar valor actualizado - 1 (porque ya lo incrementamos)
                nextHi = context.Database
                    .SqlQuery<long>(
                        FormattableStringFactory.Create(
                            $"SELECT NextHi - 1 FROM `{_tableName}` WHERE EntityName = @p0", entityName))
                    .AsEnumerable()
                    .First();
            }

            transaction.Commit();
            return nextHi;
        }
    }


    /// <summary>
    /// Generador de valores basado en el patrón HiLo (High-Low) para claves primarias en MySQL cuando una entidad es agregada al contexto.
    /// </summary>
    /// <typeparam name="TKey">Tipo de la clave a generar. Se recomienda usar <see cref="int"/> o <see cref="long"/>.</typeparam>
    /// <remarks>
    /// Este generador se basa en un contador global almacenado en la tabla HiLo y asigna bloques
    /// de identificadores para cada entidad, reduciendo la contención en la base de datos y
    /// evitando el uso de <c>AUTO_INCREMENT</c> de MySQL.
    /// 
    /// Internamente, utiliza un generador de tipo <see cref="long"/> y convierte los valores
    /// al tipo <typeparamref name="TKey"/> especificado.
    /// </remarks>
    public class HiLoValueGenerator<TKey> : ValueGenerator<TKey>
        where TKey : struct, IComparable<TKey>, IEquatable<TKey>
    {
        /// <summary>
        /// Generador interno basado en <see cref="long"/>
        /// </summary>
        private readonly HiLoValueGenerator _inner;

        /// <summary>
        /// Inicializa una nueva instancia del generador HiLo para el tipo <typeparamref name="TKey"/>.
        /// </summary>
        /// <param name="entityName">Nombre de la entidad para la cual se generan los identificadores.</param>
        /// <param name="tableName">Nombre de la tabla HiLo que contiene los valores de secuencia.</param>
        /// <param name="blockSize">Cantidad de identificadores que se asignan en cada bloque. Por defecto es 10.</param>
        public HiLoValueGenerator(string entityName, string tableName, int blockSize)
        {
            _inner = new HiLoValueGenerator(entityName, tableName, blockSize);
        }

        /// <inheritdoc/>
        public override bool GeneratesTemporaryValues => _inner.GeneratesTemporaryValues;

        /// <inheritdoc/>
        public override TKey Next(EntityEntry entry)
        {
            var value = _inner.Next(entry); // devuelve long
            return (TKey)Convert.ChangeType(value, typeof(TKey));
        }
    }
}
