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
    /// Логика взаимодействия для SearchRewiev.xaml
    /// </summary>
    public partial class SearchRewiev : UserControl
    {
        private int _id;
        private string _posterURL;
        private string _login;
        private string _review;
        private int _rate;
        private string _date;

        public SearchRewiev(int id, string posterURL, string login, int rate, string review, string date)
        {
            _id = id;
            _posterURL = posterURL;
            _login = login;
            _review = review;
            _rate = rate;
            _date = date;

            InitializeComponent();
            LoadComponent();
        }

        private void LoadComponent()
        {
            FilmPoster.Source = new BitmapImage(new Uri(_posterURL));
            UserLoginAndRate.Text = $" {_login} | {_rate}\n";
            DateOfReview.Text = _date;
            UserReview.Text = _review;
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
