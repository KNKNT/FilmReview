using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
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

namespace FilmReview.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {


        public MainPage()
        {
            InitializeComponent();
            LoadRecomendatedFilm();
            LoadFilmsPanel();
        }

        private void LoadRecomendatedFilm()
        {
            DataBase dataBase = new DataBase();
            string query = "SELECT * FROM getrandomfilm;";
            DataTable dataTable = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dataTable.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string name = row["Name"].ToString();
                string posterURL = row["URL"].ToString();
                decimal rate = Convert.ToDecimal(row["rate"]);
                string description = row["Description"].ToString();
                string login = row["Login"].ToString();
                string comment = row["comment"].ToString();

                RecomendationBorder.Child = new UiElements.AdvBanner(id, posterURL, name, rate, description, login, comment);
            }
        }

        private void LoadFilmsPanel()
        {
            DataBase dataBase = new DataBase();
            string query = "SELECT * FROM filmpanel;";
            DataTable dataTable = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dataTable.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string Name = row["Name"].ToString();
                string PosterUrl = row["PosterURL"].ToString();

                FilmsPanel.Children.Add(new UiElements.FimCard(id, Name, PosterUrl));
            }

        }

        private void HorrorButon(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.SearchPage("Хоррор"));
            }
        }

        private void ComedyButon(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.SearchPage("Комедия"));
            }
        }
        private void DramaButon(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.SearchPage("Драма"));
            }
        }
        private void ActionButon(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.SearchPage("Боевик"));
            }
        }
        private void DetectiveButon(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.SearchPage("Детектив"));
            }
        }
        private void FantasticButon(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.SearchPage("Фантастика"));
            }
        }
    }
}
