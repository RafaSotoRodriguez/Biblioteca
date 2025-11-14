using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Models;
using Biblioteca.Services;

namespace Biblioteca
{
    public partial class ConsultaPage : ContentPage
    {
        private List<Book> libros = new();

        public ConsultaPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            libros = BookService.GetBooks();
            if (rbAutor.IsChecked)
                MostrarAutores();
            else
                MostrarEditoriales();
            listaTitulos.ItemsSource = null;
            imgPortada.Source = null;
        }

        private void OnFiltroChanged(object sender, CheckedChangedEventArgs e)
        {
            if (rbAutor.IsChecked)
                MostrarAutores();
            else
                MostrarEditoriales();
        }

        private void MostrarAutores()
        {
            var autores = libros.Select(l => l.Autor).Distinct().ToList();
            listaFiltro.ItemsSource = autores;
            listaTitulos.ItemsSource = null;
            imgPortada.Source = null;
        }

        private void MostrarEditoriales()
        {
            var editoriales = libros.Select(l => l.Editorial).Distinct().ToList();
            listaFiltro.ItemsSource = editoriales;
            listaTitulos.ItemsSource = null;
            imgPortada.Source = null;
        }

        private void OnFiltroSeleccionado(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is string seleccionado)
            {
                List<Book> filtrados;
                if (rbAutor.IsChecked)
                    filtrados = libros.Where(l => l.Autor == seleccionado).ToList();
                else
                    filtrados = libros.Where(l => l.Editorial == seleccionado).ToList();
                listaTitulos.ItemsSource = filtrados;
                imgPortada.Source = null;
            }
        }

        private void OnTituloDobleClick(object sender, TappedEventArgs e)
        {
            if (sender is Label lbl && lbl.BindingContext is Book libro)
            {
                if (!string.IsNullOrWhiteSpace(libro.Imagen))
                    imgPortada.Source = ImageSource.FromFile(libro.Imagen);
                else
                    imgPortada.Source = null;
            }
        }
    }
}


