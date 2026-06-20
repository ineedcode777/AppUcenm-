using System;
using System.IO;
using SQLite;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Appucenm.Models
{
    // Esta clase representa a una persona.
    // Cada propiedad se convierte en una columna de la tabla en SQLite.
    public class personas
    {
        // Id único de cada persona. Se genera solo (1, 2, 3...).
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Datos básicos de la persona.
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        // La foto se guarda como texto (Base64), porque SQLite no guarda imágenes.
        public string FotoBase64 { get; set; } = string.Empty;

        // Emoji que el usuario elige como avatar (si no usa foto).
        public string Emoji { get; set; } = string.Empty;

        // Lo que se muestra en el círculo si NO hay foto:
        // el emoji elegido, o la primera letra del nombre.
        [SQLite.Ignore]
        public string Avatar
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Emoji))
                    return Emoji;
                if (string.IsNullOrWhiteSpace(Nombre))
                    return "?";
                return Nombre.Substring(0, 1).ToUpper();
            }
        }

        // Convierte el texto Base64 de vuelta en una imagen que se puede mostrar.
        [SQLite.Ignore]
        public ImageSource FotoImagen
        {
            get
            {
                // VALIDACIÓN CRÍTICA: si no hay foto, devolvemos null.
                // Intentar convertir un texto vacío hace que la app se cierre (crash).
                if (string.IsNullOrEmpty(FotoBase64))
                    return null;

                // Convierte el texto Base64 en bytes, y los bytes en imagen.
                byte[] bytes = Convert.FromBase64String(FotoBase64);
                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
        }
    }
}