using FilmReview.Pages;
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

namespace FilmReview.UiElements
{
    /// <summary>
    /// Логика взаимодействия для SearchTableitem.xaml
    /// </summary>
    public partial class SearchTableitem : UserControl
    {
        private int _id;
        private string _posterURL;
        private string _name;
        private decimal _rate;
        private int _year;
        private string _genres;
        
        public SearchTableitem(int id, string posterURL, string name, decimal rate, int year, string genres)
        {
            _id = id;
            _posterURL = posterURL;
            _name = name;
            _rate = rate;
            _year = year;
            _genres = genres;

            InitializeComponent();
            LoadFilm();
        }

        private void LoadFilm()
        {
            FilmPoster.Source = new BitmapImage(new Uri(_posterURL));
            FilmName.Text = _name;
            FilmRate.Text = _rate.ToString();
            FilmGenresandYear.Text = $"{_genres}, {_year}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main)
            {
                main.NavigateToPage(new FilmPage(_id));
            }
        }
    }
}
