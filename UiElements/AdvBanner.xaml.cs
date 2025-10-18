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
    /// Логика взаимодействия для AdvBanner.xaml
    /// </summary>
    public partial class AdvBanner : UserControl
    {
        private int _id;
        private string _posterUrl;
        private string _name;
        private decimal _rate;
        private string _description;
        private string _login;
        private string _comment;

        public AdvBanner(int id, string posterUrl, string name, decimal rate, string description, string login, string comment)
        {
            _id = id;
            _posterUrl = posterUrl;
            _name = name;
            _rate = rate;
            _description = description;
            _login = login;
            _comment = comment;

            InitializeComponent();
            LoadBanner();
        }

        private void LoadBanner()
        {
            PosterUrl.Source = new BitmapImage(new Uri(_posterUrl));
            Name.Text = _name;
            Rate.Text = _rate.ToString();
            Description.Text = _description;
            Comment.Text = $"{_login}: {_comment}";
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.FilmPage(_id));
            }
        }
    }
}
