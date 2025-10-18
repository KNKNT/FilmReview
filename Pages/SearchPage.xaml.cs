using FilmReview.UiElements;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

namespace FilmReview.Pages
{
    /// <summary>
    /// Логика взаимодействия для SearchPage.xaml
    /// </summary>
    public partial class SearchPage : Page
    {
        private string query = "SELECT id, url, name, rating, year, genres FROM filmpage";

        //Для отзывов
        public SearchPage(int commentsMode)
        {
            InitializeComponent();
            LoadReviews();

            GenresTextBlock.Text = "Отзывы";
        }

        //Для фильмов
        public SearchPage(string genres = "*", string searchValue = null)
        {
            switch (genres)
            {
                case
                    "Хоррор":
                    query += $" WHERE Genres LIKE '%{genres}%'ORDER BY Rating DESC;";
                    break;
                case
                    "Комедия":
                    query += $" WHERE Genres LIKE '%{genres}%'ORDER BY Rating DESC;";
                    break;
                case
                    "Драма":
                    query += $" WHERE Genres LIKE '%{genres}%'ORDER BY Rating DESC;";
                    break;
                case
                    "Боевик":
                    query += $" WHERE Genres LIKE '%{genres}%'ORDER BY Rating DESC;";
                    break;
                case
                    "Детектив":
                    query += $" WHERE Genres LIKE '%{genres}%'ORDER BY Rating DESC;";
                    break;
                case
                    "Фантастика":
                    query += $" WHERE Genres LIKE '%{genres}%'ORDER BY Rating DESC;";
                    break;
                default: 
                    query = "SELECT id, url, name, rating, year, genres FROM filmpage";
                    break;
            }

            InitializeComponent();
            LoadFilms(searchValue);

            GenresTextBlock.Text = (searchValue == "") ? genres : searchValue;
        }


        public void LoadReviews()
        {
            DataBase dataBase = new DataBase();
            string query = "SELECT * FROM reviewspage";
            DataTable dataTable = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dataTable.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string posterURL = row["URL"].ToString();
                string login = row["Login"].ToString();
                int rate = Convert.ToInt32(row["Rate"]);
                string date = String.Format("{0:dd.MM.yyyy}", Convert.ToDateTime(row["Date"]));
                string review = row["Review"].ToString();

                FilmGrid.Children.Add(new UiElements.SearchRewiev(id, posterURL, login, rate, review, date));
            }
        }

        public void LoadFilms(string searchValue)
        {
            DataBase dataBase = new DataBase();
            List<MySqlParameter> sqlParams = new List<MySqlParameter>();
            string searchParams = "";

            if (!string.IsNullOrEmpty(searchValue))
            {
                searchParams = $" WHERE Name LIKE @searchValue";
                sqlParams.Add(new MySqlParameter("@searchValue", $"%{searchValue}%"));
            }

            DataTable dataTable = dataBase.ExecuteQuery(query + searchParams, sqlParams.Count > 0 ? sqlParams.ToArray() : null);

            foreach (DataRow row in dataTable.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string posterURL = row["URL"].ToString();
                string name = row["Name"].ToString();
                decimal rating = Convert.ToDecimal(row["Rating"]);
                int year = Convert.ToInt32(row["Year"]);
                string genres = row["Genres"].ToString();

                FilmGrid.Children.Add(new UiElements.SearchTableitem(id, posterURL, name, rating, year, genres));
            }
        }      
    }
}
