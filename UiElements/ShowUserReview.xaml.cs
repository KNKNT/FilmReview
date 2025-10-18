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
    /// Логика взаимодействия для ShowUserReview.xaml
    /// </summary>
    public partial class ShowUserReview : UserControl
    {

        private string _filmName;
        private string _filmReview;
        private int _rate;
        private string _date;

        public ShowUserReview(string filmName, string filmReview, int rate, string date)
        {
            _filmName = filmName;
            _filmReview = filmReview;
            _rate = rate;
            _date = date;

            InitializeComponent();
            LoadComponent();
        }

        private void LoadComponent()
        {
            FilmName.Text = _filmName;
            FilmRate.Text = _rate.ToString();
            FilmReview.Text = _filmReview;
            FilmReviewDate.Text = _date;    
        }
    }
}
