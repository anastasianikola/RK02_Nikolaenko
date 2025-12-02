using MovieCatalogApp.Data;
using RK02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RK02.Pages
{
    /// <summary>
    /// Логика взаимодействия для Guest.xaml
    /// </summary>
    public partial class Guest : Page
    {
        private List<Movie> allMovies;
        public Guest()
        {
            InitializeComponent();
            LoadMovies();
        }
        private void LoadMovies()
        {
            var db = FakeDatabase.GetContext();
            allMovies = db.Movies.ToList();
            
            foreach (var movie in allMovies)
            {
                movie.Genre = db.Genres.FirstOrDefault(g => g.Id == movie.GenreId);
            }

            lvMovies.ItemsSource = allMovies;
        }
        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void cbGenre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }
    }
}
