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
using FilmReview.Pages;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;

namespace FilmReview
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int _id;
        private string _login;
        private string _role;
        private string _date;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(int id)
        {
            _id = id;

            InitializeComponent();
            NavigateToPage(new MainPage());
            GetUserInfo();

            ProfileText.Text = _login;
        }

        private void Logo_MouseDown(object sender, MouseButtonEventArgs e) => NavigateToPage(new MainPage());
        private void FilmButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(new SearchPage());
        private void ReviewsButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(new SearchPage(0));
        private void ProfileButton_Click(object sender, RoutedEventArgs e) => NavigateToPage(new ProfilePage(_id, _login, _role, _date));
        public void NavigateToPage(Page page) => NavigationFrame.Navigate(page);

        private void Search_MouseDown(object sender, MouseButtonEventArgs e)
        {
            string searchValue = SearchTextBox.Text;

            NavigateToPage(new SearchPage("*", searchValue));
        }

        private void GetUserInfo()
        {
            DataBase data = new DataBase();
            string query = $"SELECT * FROM users WHERE IdUser = {_id}";
            DataTable dt = data.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                _login = row["Login"].ToString();
                _role = row["Role"].ToString() ;
                _date = row["CreatedAt"].ToString();
            }
        }
    }
}
