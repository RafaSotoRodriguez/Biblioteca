using Microsoft.Maui.Controls;
using System;
using Biblioteca.Models;
using Biblioteca.Services;

namespace Biblioteca
{
    public partial class AltaPage : ContentPage
    {
        private string imagePath = string.Empty;

        public AltaPage()
        {
            InitializeComponent();
        }

        private async void OnSeleccionarImagenClicked(object sender, EventArgs e)
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Seleccione una imagen",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                imagePath = result.FullPath;
                imgPortada.Source = ImageSource.FromFile(imagePath);
            }
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text;
            string autor = txtAutor.Text;
            string editorial = txtEditorial.Text;

            if (string.IsNullOrWhiteSpace(titulo) ||
                string.IsNullOrWhiteSpace(autor) ||
                string.IsNullOrWhiteSpace(editorial) ||
                string.IsNullOrWhiteSpace(imagePath))
            {
                await DisplayAlert("Error", "Debe completar todos los campos y seleccionar una imagen.", "OK");
                return;
            }

            Book nuevoLibro = new Book
            {
                Titulo = titulo,
                Autor = autor,
                Editorial = editorial,
                Imagen = imagePath
            };

            BookService.AddBook(nuevoLibro);

            await DisplayAlert("Éxito", "Libro guardado correctamente.", "OK");

            LimpiarCampos();
        }

        private void OnLimpiarClicked(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtTitulo.Text = string.Empty;
            txtAutor.Text = string.Empty;
            txtEditorial.Text = string.Empty;
            imgPortada.Source = null;
            imagePath = string.Empty;
        }
    }
}