using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using RManuel.MySQL.EntityFrameworkCore.HiLo.Metadata;

namespace RManuel.MySQL.EntityFrameworkCore.HiLo.Infrastructure
{
    public class HiLoService
    {
        private readonly HiLoOptions _options;

        public HiLoService(HiLoOptions options)
        {
            _options = options;
        }

        public long GetNextHi(DbContext context, string entityName)
        {
            var table = _options.TableName;

            // Usar transacción para seguridad
            using var transaction = context.Database.BeginTransaction();

            // Intentar update
            var rows = context.Database.ExecuteSql(
                FormattableStringFactory.Create(
                    $"UPDATE `{table}` SET NextHi = NextHi + 1 WHERE EntityName = @p0",
                    entityName));

            long nextHi;

            if (rows == 0)
            {
                // No existía fila → insertar
                context.Database.ExecuteSql(
                    FormattableStringFactory.Create(
                        $"INSERT INTO `{table}` (EntityName, NextHi) VALUES (@p0, 1)",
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
                            $"SELECT NextHi - 1 FROM `{table}` WHERE EntityName = @p0", entityName))
                    .AsEnumerable()
                    .First();
            }

            transaction.Commit();
            return nextHi;
        }
    }
}
