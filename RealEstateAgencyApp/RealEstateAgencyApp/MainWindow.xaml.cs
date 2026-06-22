using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RealEstateAgencyApp.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Кнопка входа
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ID_User, FullName, Role
                        FROM Users
                        WHERE Login = @Login AND Password = @Password";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = Convert.ToInt32(reader["ID_User"]);
                                string fullName = reader["FullName"].ToString();
                                string role = reader["Role"].ToString();

                                // Клиент
                                if (role == "Client")
                                {
                                    ClientWindow clientWindow = new ClientWindow(userId, fullName);
                                    clientWindow.Show();
                                    Close();
                                }
                                // Администратор / риэлтор
                                else if (role == "Admin" || role == "Realtor")
                                {
                                    AdminWindow adminWindow = new AdminWindow();
                                    adminWindow.Show();
                                    Close();
                                }
                                else
                                {
                                    MessageBox.Show("Неизвестная роль пользователя: " + role,
                                                    "Ошибка",
                                                    MessageBoxButton.OK,
                                                    MessageBoxImage.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль.",
                                                "Ошибка входа",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при входе:\n" + ex.Message,
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        // Кнопка регистрации
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            Close();
        }
    }
}