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
    /// Логика взаимодействия для FimCard.xaml
    /// </summary>
    public partial class FimCard : UserControl
    {
        private int _id;
        private string _filmName;
        private string _imageURL;

        public FimCard(int id, string filmName, string imageURL)
        {
            _id = id;
            _filmName = filmName;
            _imageURL = imageURL;

            InitializeComponent();
            LoadFilm();
        }

        private void LoadFilm()
        {
            FilmName.Text = _filmName;
            FilmPoster.Source = new BitmapImage(new Uri(_imageURL));
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow window)
            {
                window.NavigateToPage(new Pages.FilmPage(_id));
            }
        }
    }
}
