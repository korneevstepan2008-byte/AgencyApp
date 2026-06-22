using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateAgencyApp
{
    public partial class AddUserWindow : Window
    {
        public AddUserWindow()
        {
            InitializeComponent();
            RoleComboBox.SelectedIndex = 2; // Client по умолчанию
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // проверка логина
                    string checkLoginQuery = "SELECT COUNT(*) FROM Users WHERE Login = @Login";
                    using (SqlCommand checkCmd = new SqlCommand(checkLoginQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Login", login);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }

                    int newUserId;

                    // 1. добавляем в Users
                    string insertUserQuery = @"
                        INSERT INTO Users (FullName, Login, Password, Role)
                        VALUES (@FullName, @Login, @Password, @Role);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertUserQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Login", login);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Role", role);

                        newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2. синхронизация
                    if (role == "Realtor")
                    {
                        string insertRealtorQuery = @"
                            INSERT INTO Realtor (FullName, Contacts, Documents, ID_User)
                            VALUES (@FullName, @Contacts, @Documents, @ID_User)";

                        using (SqlCommand cmd = new SqlCommand(insertRealtorQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@FullName", fullName);
                            cmd.Parameters.AddWithValue("@Contacts", "");
                            cmd.Parameters.AddWithValue("@Documents", "");
                            cmd.Parameters.AddWithValue("@ID_User", newUserId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (role == "Client")
                    {
                        string insertBuyerQuery = @"
                            INSERT INTO Buyer (ID_Realtor, FullName, Contacts, Documents, ID_User)
                            VALUES (@ID_Realtor, @FullName, @Contacts, @Documents, @ID_User)";

                        using (SqlCommand cmd = new SqlCommand(insertBuyerQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@ID_Realtor", 1);
                            cmd.Parameters.AddWithValue("@FullName", fullName);
                            cmd.Parameters.AddWithValue("@Contacts", "");
                            cmd.Parameters.AddWithValue("@Documents", "");
                            cmd.Parameters.AddWithValue("@ID_User", newUserId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Пользователь успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления пользователя: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}