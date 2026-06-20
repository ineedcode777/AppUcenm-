using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Appucenm.Models;
using Appucenm.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace Appucenm.ViewModels
{
    // El ViewModel es el "cerebro" de la pantalla.
    // Conecta los datos del formulario con la base de datos.
    public class PersonaViewModel : INotifyPropertyChanged
    {
        private DatabaseService _servicio = new DatabaseService();

        // Guarda el Id de la persona que se está editando.
        // Si es 0, significa que estamos creando una nueva.
        private int _idEnEdicion = 0;

        // ---- PROPIEDADES DEL FORMULARIO ----
        private string _nombre = string.Empty;
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; Avisar(nameof(Nombre)); }
        }

        private string _apellidos = string.Empty;
        public string Apellidos
        {
            get => _apellidos;
            set { _apellidos = value; Avisar(nameof(Apellidos)); }
        }

        private DateTime _fechaNacimiento = DateTime.Now;
        public DateTime FechaNacimiento
        {
            get => _fechaNacimiento;
            set { _fechaNacimiento = value; Avisar(nameof(FechaNacimiento)); }
        }

        private string _correo = string.Empty;
        public string Correo
        {
            get => _correo;
            set { _correo = value; Avisar(nameof(Correo)); }
        }

        private string _telefono = string.Empty;
        public string Telefono
        {
            get => _telefono;
            set { _telefono = value; Avisar(nameof(Telefono)); }
        }

        // Guarda la foto tomada, como texto Base64.
        private string _fotoBase64 = string.Empty;
        public string FotoBase64
        {
            get => _fotoBase64;
            set { _fotoBase64 = value; Avisar(nameof(FotoBase64)); }
        }

        // Emoji seleccionado en el formulario.
        private string _emoji = string.Empty;
        public string Emoji
        {
            get => _emoji;
            set { _emoji = value; Avisar(nameof(Emoji)); }
        }

        // Lista de emojis que el usuario puede elegir.
        public List<string> EmojisDisponibles { get; } = new List<string>
        {
            "👤", "🧑", "👩", "👨", "👴", "👵", "🧒", "⭐", "❤️", "🐱", "🐶", "🌟"
        };

        // Texto del botón principal: cambia entre "Guardar" y "Actualizar".
        private string _textoBoton = "Guardar";
        public string TextoBoton
        {
            get => _textoBoton;
            set { _textoBoton = value; Avisar(nameof(TextoBoton)); }
        }

        // ---- LISTA DE PERSONAS ----
        public ObservableCollection<personas> ListaPersonas { get; set; }
            = new ObservableCollection<personas>();

        // ---- COMANDOS (los botones) ----
        public ICommand GuardarCommand { get; }
        public ICommand CargarCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand LimpiarCommand { get; }
        public ICommand TomarFotoCommand { get; }
        public ICommand SeleccionarEmojiCommand { get; }

        public PersonaViewModel()
        {
            GuardarCommand = new Command(async () => await Guardar());
            CargarCommand = new Command(async () => await Cargar());
            EditarCommand = new Command<personas>(EditarPersona);
            EliminarCommand = new Command<personas>(async (p) => await EliminarPersona(p));
            LimpiarCommand = new Command(LimpiarFormulario);
            TomarFotoCommand = new Command(async () => await TomarFoto());
            SeleccionarEmojiCommand = new Command<string>((e) => Emoji = e);

            // Carga la lista al abrir la app.
            _ = Cargar();
        }

        // GUARDAR o ACTUALIZAR: decide según si estamos editando o creando.
        private async Task Guardar()
        {
            // Validación simple: el nombre no puede estar vacío.
            if (string.IsNullOrWhiteSpace(Nombre))
                return;

            var persona = new personas
            {
                Id = _idEnEdicion,
                Nombre = Nombre,
                Apellidos = Apellidos,
                FechaNacimiento = FechaNacimiento,
                Correo = Correo,
                Telefono = Telefono,
                FotoBase64 = FotoBase64,
                Emoji = Emoji
            };

            if (_idEnEdicion == 0)
                await _servicio.GuardarPersona(persona);   // nueva
            else
                await _servicio.ActualizarPersona(persona); // editada

            LimpiarFormulario();
            await Cargar();
        }

        // TOMAR FOTO: pide permiso, abre la cámara y convierte la foto a Base64.
        private async Task TomarFoto()
        {
            // 1. Pide permiso de cámara al usuario.
            var permiso = await Permissions.RequestAsync<Permissions.Camera>();
            if (permiso != PermissionStatus.Granted)
                return; // si no da permiso, no hacemos nada

            // 2. Revisa si el dispositivo permite usar la cámara.
            if (!MediaPicker.Default.IsCaptureSupported)
                return;

            // 3. Abre la cámara y espera la foto.
            FileResult foto = await MediaPicker.Default.CapturePhotoAsync();
            if (foto == null)
                return; // si canceló, no hacemos nada

            // 4. Convierte la foto en bytes.
            using Stream flujo = await foto.OpenReadAsync();
            using MemoryStream memoria = new MemoryStream();
            await flujo.CopyToAsync(memoria);
            byte[] bytes = memoria.ToArray();

            // 5. Convierte los bytes en texto Base64.
            FotoBase64 = Convert.ToBase64String(bytes);
        }

        // EDITAR: toma la persona seleccionada y la pone en el formulario.
        private void EditarPersona(personas persona)
        {
            if (persona == null)
                return;

            _idEnEdicion = persona.Id;   // recordamos a quién editamos
            Nombre = persona.Nombre;
            Apellidos = persona.Apellidos;
            FechaNacimiento = persona.FechaNacimiento;
            Correo = persona.Correo;
            Telefono = persona.Telefono;
            FotoBase64 = persona.FotoBase64;
            Emoji = persona.Emoji;

            TextoBoton = "Actualizar"; // el botón cambia de texto
        }

        // ELIMINAR: borra la persona de la base de datos.
        private async Task EliminarPersona(personas persona)
        {
            if (persona == null)
                return;

            await _servicio.EliminarPersona(persona);
            await Cargar();
        }

        // CARGAR: trae todas las personas de la base.
        private async Task Cargar()
        {
            var lista = await _servicio.ObtenerPersonas();
            ListaPersonas.Clear();
            foreach (var p in lista)
                ListaPersonas.Add(p);
        }

        // LIMPIAR: deja el formulario en blanco y sale del modo edición.
        private void LimpiarFormulario()
        {
            _idEnEdicion = 0;
            Nombre = string.Empty;
            Apellidos = string.Empty;
            FechaNacimiento = DateTime.Now;
            Correo = string.Empty;
            Telefono = string.Empty;
            FotoBase64 = string.Empty;
            Emoji = string.Empty;
            TextoBoton = "Guardar";
        }

        // ---- MECANISMO DE AVISO ----
        public event PropertyChangedEventHandler PropertyChanged;

        private void Avisar(string propiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }
    }
}