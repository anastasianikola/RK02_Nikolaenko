using MovieCatalogApp.Data;
using RK02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RK02.Pages
{
    public partial class Client : Page
    {
        private List<Movie> Movies; 

        public Client()
        {
            InitializeComponent();
            LoadData();
        }        

        private void LoadData()
        {
            var db = FakeDatabase.GetContext();
            
            Movies = db.Movies
                .Select(m => new Movie
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Rating = m.Rating,
                    GenreId = m.GenreId,
                    Genre = db.Genres.FirstOrDefault(g => g.Id == m.GenreId)
                })
                .ToList();
            
            cbGenre.Items.Clear();
            cbGenre.Items.Add("Все жанры");
            foreach (var genre in db.Genres.OrderBy(g => g.Name))
                cbGenre.Items.Add(genre.Name);

            cbGenre.SelectedIndex = 0;
            cbSort.SelectedIndex = 0;         
        }
    }
}