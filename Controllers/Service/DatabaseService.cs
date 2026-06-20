using System.IO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using Appucenm.Models;

namespace Appucenm.Services
{
    // Esta clase se comunica directamente con la base de datos SQLite.
    // Aquí se abre la conexión y se hacen las operaciones (guardar, listar, etc.).
    public class DatabaseService
    {
        // "_conexion" es el puente hacia el archivo de la base de datos.
        private SQLiteAsyncConnection _conexion;

        // Este método prepara la base de datos antes de usarla.
        // Se asegura de que la conexión exista y de que la tabla esté creada.
        private async Task IniciarBaseDeDatos()
        {
            // Si la conexión ya existe, no hace nada más.
            if (_conexion != null)
                return;

            // Define dónde se guardará el archivo de la base de datos en el teléfono.
            string ruta = Path.Combine(FileSystem.AppDataDirectory, "personas.db");

            // Abre la conexión con ese archivo.
            _conexion = new SQLiteAsyncConnection(ruta);

            // Crea la tabla "personas" si todavía no existe.
            await _conexion.CreateTableAsync<personas>();
        }

        // GUARDAR: inserta una persona nueva en la base de datos.
        public async Task<int> GuardarPersona(personas persona)
        {
            await IniciarBaseDeDatos();
            return await _conexion.InsertAsync(persona);
        }

        // LISTAR: trae todas las personas guardadas.
        public async Task<List<personas>> ObtenerPersonas()
        {
            await IniciarBaseDeDatos();
            return await _conexion.Table<personas>().ToListAsync();
        }

        // ACTUALIZAR: guarda los cambios de una persona que ya existe.
        public async Task<int> ActualizarPersona(personas persona)
        {
            await IniciarBaseDeDatos();
            return await _conexion.UpdateAsync(persona);
        }

        // ELIMINAR: borra una persona de la base de datos.
        public async Task<int> EliminarPersona(personas persona)
        {
            await IniciarBaseDeDatos();
            return await _conexion.DeleteAsync(persona);
        }
    }
}