using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Pkcs;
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
using System.Windows.Shapes;

namespace FilmReview
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        private bool _registration = true;
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == SignInButton)
            {
                _registration = false;

                RegButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ebe5cd"));
                SignInButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#212121"));

                SignInButton.Style = (Style)FindResource("ActiveButton");
                RegButton.Style = (Style)FindResource("RoundButton");

            }
            else if (clickedButton == RegButton)
            {
                _registration = true;

                RegButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#212121"));
                SignInButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ebe5cd"));

                SignInButton.Style = (Style)FindResource("RoundButton");
                RegButton.Style = (Style)FindResource("ActiveButton");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ProcessAuthentication();
        }

        private void ProcessAuthentication()
        {
            string login = loginTextBox?.Text;
            string password = passwordBox?.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_registration)
            {
                RegisterUser(login, password);
            }
            else
            {
                LoginUser(login, password);
            }
        }

        private void RegisterUser(string login, string password)
        {
            DataBase dataBase = new DataBase();
            
            if (dataBase.UserExist(login))
            {
                MessageBox.Show("Этот логин уже занят другим пользователем:(\nНе волнуйтесь, в незмедлительном порядке мы прострелим ему колени");
                return;
            }

            try
            {
                string hashedPassword = PasswordHasher.HashPassword(password);
                List<MySqlParameter> sqlParams = new List<MySqlParameter>();
                string query = "INSERT INTO users(Login, Hash) VALUES(@login, @hash);";

                sqlParams.Add(new MySqlParameter("@login", $"{login}"));
                sqlParams.Add(new MySqlParameter("@hash", $"{hashedPassword}"));

                dataBase.ExecuteQuery(query, sqlParams.ToArray());

                MessageBox.Show("Регистрация успешна!" + hashedPassword);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}");
            }
        }

        private void LoginUser(string login, string password)
        {
            try
            {
                List<MySqlParameter> parameters = new List<MySqlParameter>();
                DataBase dataBase = new DataBase();
                string query = "SELECT IdUser, Hash FROM users where login = @login;";

                parameters.Add(new MySqlParameter("@login", $"{login}"));

                DataTable dataTable = dataBase.ExecuteQuery(query, parameters.ToArray());


                string storedHash = dataTable.Rows[0]["Hash"].ToString();
                int id = Convert.ToInt32( dataTable.Rows[0]["IdUser"]);

                if (string.IsNullOrEmpty(storedHash))
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool isPasswordValid = PasswordHasher.VerifyPassword(password, storedHash);

                if (isPasswordValid)
                {
                    MessageBox.Show("Вход выполнен успешно!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    MainWindow mainWindow = new MainWindow(id);
                    mainWindow.Show();
                    Application.Current.MainWindow = mainWindow;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        
    }
}
