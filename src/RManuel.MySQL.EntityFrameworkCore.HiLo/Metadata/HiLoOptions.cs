namespace RManuel.MySQL.EntityFrameworkCore.HiLo.Metadata
{
    /// <summary>
    /// Opciones para configurar el HiLo cuando una entidad es agregada al contexto
    /// </summary>
    public class HiLoOptions
    {
        /// <summary>
        /// Tamaño del bloque de IDs reservados en memoria.
        /// </summary>
        public int BlockSize { get; set; } = 10;

        /// <summary>
        /// Nombre de la tabla HiLo en la base de datos.
        /// </summary>
        public string TableName { get; set; } = "__HiLo";
    }
}
