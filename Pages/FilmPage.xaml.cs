using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Логика взаимодействия для FilmPage.xaml
    /// </summary>
    public partial class FilmPage : Page
    {
        private int _id;

        private string _imageUrl;
        private string _filmName;
        private decimal _rate;
        private string _discription;
        private string _director;
        private int _duration;
        private int _year;
        private string _genres;
        private string _reviews = String.Empty;

        public FilmPage(int id)
        {          
            _id = id;
            
            InitializeComponent();
            LoadFilmPage();
        }

        public void GetFilmFromDataBase()
        {
            DataBase dataBase = new DataBase();
            string query = $"SELECT * FROM filmpage where id = {_id};";
            DataTable dataTable = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dataTable.Rows)
            {
                _imageUrl = row["URL"].ToString();
                _filmName = row["Name"].ToString();
                _rate = Convert.ToDecimal(row["Rating"]);
                _discription = row["Description"].ToString() ;
                _director = row["Director"].ToString();
                _duration = Convert.ToInt32(row["Duration"]);
                _year = Convert.ToInt32(row["Year"]);
                _genres = row["Genres"].ToString();
            }
        }

        public void GetFilmReviewsFromDataBase()
        {
            DataBase dataBase = new DataBase();
            string query = $"SELECT* FROM showreviews where name = '{_filmName}'";
            DataTable dataTable = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dataTable.Rows)
            {
                string login = row["Login"].ToString();
                string rate = row["Rating"].ToString();
                string date = String.Format("{0:dd.MM.yyyy}", Convert.ToDateTime(row["Date"]));
                string comment = row["Comment"].ToString();

                _reviews += $"{login} | {date} | {rate}: {comment} \n\n";
            }
        }

        private void LoadFilmPage()
        {
            GetFilmFromDataBase();
            GetFilmReviewsFromDataBase();

            FilmPoster.Source = new BitmapImage(new Uri(_imageUrl));
            FilmName.Text = _filmName;
            FilmRate.Text = Convert.ToString(_rate);
            FilmDiscription.Text = _discription;
            FilmDirector.Text = _director;
            FilmGenres.Text = _genres;
            FilmDuration.Text = Convert.ToString(_duration);
            FilmYear.Text = Convert.ToString(_year);
            FilmComments.Text = _reviews;
        }
    }
}
