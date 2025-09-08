using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace RManuel.MySQL.EntityFrameworkCore.HiLo.Generators
{
    /// <summary>
    /// Genera valores para las propiedades cuando una entidad es agregada al contexto
    /// </summary>
    public class HiLoValueGenerator : ValueGenerator<long>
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
}
