using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private int _id;
        private string _login;
        private string _role;
        private string _createDate;


        public ProfilePage(int id, string login, string role, string date)
        {
            _id = id;
            _login = login;
            _role = role;
            _createDate = date;

            InitializeComponent();
            LoadUserReviews();
            LoadUserWatchList();
            LoadStaticInformation();
        }

        private void LoadStaticInformation()
        {
            Login.Text = _login;
            Role.Text = _role;
            Date.Text = _createDate;
        }

        private void LoadUserWatchList()
        {
            DataBase dataBase = new DataBase();
            string query = $"SELECT * FROM showwatchlist where UserId = {_id}";
            DataTable dt = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["idFilm"]);
                string URL = row["URL"].ToString();
                string name = Convert.ToString(row["Name"]);
                decimal rate = Convert.ToDecimal(row["Rate"]);
                string genres = row["Genres"].ToString();
                int year = Convert.ToInt32(row["Year"]);
                string date = String.Format("{0:dd.MM.yyyy}", Convert.ToDateTime(row["Date"]));

                WatchListPanel.Children.Add(new UiElements.WatchList(id, URL, name, rate, year, genres, date));
            }
        }

        private void LoadUserReviews()
        {
            DataBase dataBase = new DataBase();
            string query = $"SELECT * FROM showreviews WHERE id = {_id}";
            DataTable dt = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                string name = Convert.ToString(row["Name"]);
                int rate = Convert.ToInt32(row["Rating"]);
                string date = String.Format("{0:dd.MM.yyyy}", Convert.ToDateTime(row["Date"]));
                string review = row["Comment"].ToString();

                ReviewsPanel.Children.Add(new UiElements.ShowUserReview(name, review, rate, date));
            }
        }

        

        #region Добавить фильм
        private void AddNewFilm(string filmName, string description, string genres, int duration, string director, string posterURL, int year)
        {
            List<MySqlParameter> mySqlParameters = new List<MySqlParameter>();
            DataBase dataBase = new DataBase();
            string query = "CALL AddFilm(@filmName, @description, @genres, @duration, @director, @posterURL, @year);";

            mySqlParameters.Add(new MySqlParameter("@filmName", $"{filmName}"));
            mySqlParameters.Add(new MySqlParameter("@description", $"{description}"));
            mySqlParameters.Add(new MySqlParameter("@genres", $"{genres}"));
            mySqlParameters.Add(new MySqlParameter("@duration", $"{duration}"));
            mySqlParameters.Add(new MySqlParameter("@director", $"{director}"));
            mySqlParameters.Add(new MySqlParameter("@posterURL", $"{posterURL}"));
            mySqlParameters.Add(new MySqlParameter("@year", $"{year}"));

            DataTable dt = dataBase.ExecuteQuery(query, mySqlParameters.ToArray());

        }
        private void AddFilmButton_Click(object sender, RoutedEventArgs e)
        {
            TextBox[] addFilmTextboxes =
            {
                FilmName, Description, Director, Genres, Year,Duration, PosterURL
            };

            if (!ValidateFields(addFilmTextboxes))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }

            string filmName = addFilmTextboxes[0].Text;
            string description = addFilmTextboxes[1].Text;
            string director = addFilmTextboxes[2].Text;
            string genres = addFilmTextboxes[3].Text;
            int year = Convert.ToInt32(addFilmTextboxes[4].Text);
            int duration = Convert.ToInt32(addFilmTextboxes[5].Text);
            string poster = addFilmTextboxes[6].Text;

            AddNewFilm(filmName, description, genres, duration, director, poster, year);
            LoadListFilm();

            foreach (var value in addFilmTextboxes)
            {
                value.Text = "";
            }
        }


        #endregion
        private void LoadListFilm()
        {
            FilmsComboBox.Items.Clear();
            DataBase dataBase = new DataBase();
            string query = $"SELECT Name FROM film";
            DataTable dt = dataBase.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                string name = Convert.ToString(row["Name"]);

                FilmsComboBox.Items.Add(name);
                
            }
        }

        private bool ValidateFields(TextBox[] textBoxes)
        {
            foreach (TextBox textBox in textBoxes)
            {
                if (string.IsNullOrEmpty(textBox.Text))
                {
                    return false;
                }
            }
            return true;
        }

        private void Label_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            LoadListFilm();
        }

        private void DeleteFilmButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(FilmsComboBox.Text))
            {
                DataBase dataBase = new DataBase();
                string query = $"DELETE FROM film WHERE (Name = '{FilmsComboBox.Text}');";
                DataTable dt = dataBase.ExecuteQuery(query);

                LoadListFilm();

                FilmsComboBox.SelectedItem = -1;
            }
        }
    }
}
