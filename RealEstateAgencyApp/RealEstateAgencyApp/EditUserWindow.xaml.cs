using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace RealEstateAgencyApp
{
    public partial class EditUserWindow : Window
    {
        private int _userId;
        private string _oldRole;

        public EditUserWindow(int userId, string fullName, string login, string password, string role)
        {
            InitializeComponent();

            _userId = userId;
            _oldRole = role;

            FullNameTextBox.Text = fullName;
            LoginTextBox.Text = login;
            PasswordTextBox.Text = password;

            foreach (ComboBoxItem item in RoleComboBox.Items)
            {
                if (item.Content.ToString() == role)
                {
                    RoleComboBox.SelectedItem = item;
                    break;
                }
            }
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

            string newRole = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString();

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

                    // Проверка логина (кроме текущего пользователя)
                    string checkLoginQuery = @"
                        SELECT COUNT(*) 
                        FROM Users 
                        WHERE Login = @Login AND ID_User <> @ID_User";

                    using (SqlCommand checkCmd = new SqlCommand(checkLoginQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Login", login);
                        checkCmd.Parameters.AddWithValue("@ID_User", _userId);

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

                    // 1. Обновляем Users
                    string updateUserQuery = @"
                        UPDATE Users
                        SET FullName = @FullName,
                            Login = @Login,
                            Password = @Password,
                            Role = @Role
                        WHERE ID_User = @ID_User";

                    using (SqlCommand cmd = new SqlCommand(updateUserQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Login", login);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Role", newRole);
                        cmd.Parameters.AddWithValue("@ID_User", _userId);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Если роль не изменилась — просто обновляем связанную таблицу
                    if (_oldRole == newRole)
                    {
                        if (newRole == "Realtor")
                        {
                            string updateRealtorQuery = @"
                                UPDATE Realtor
                                SET FullName = @FullName
                                WHERE ID_User = @ID_User";

                            using (SqlCommand cmd = new SqlCommand(updateRealtorQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@FullName", fullName);
                                cmd.Parameters.AddWithValue("@ID_User", _userId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (newRole == "Client")
                        {
                            string updateBuyerQuery = @"
                                UPDATE Buyer
                                SET FullName = @FullName
                                WHERE ID_User = @ID_User";

                            using (SqlCommand cmd = new SqlCommand(updateBuyerQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@FullName", fullName);
                                cmd.Parameters.AddWithValue("@ID_User", _userId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        // 3. Если роль изменилась — пересоздаём связь
                        if (_oldRole == "Realtor")
                        {
                            string deleteRealtorQuery = "DELETE FROM Realtor WHERE ID_User = @ID_User";
                            using (SqlCommand cmd = new SqlCommand(deleteRealtorQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@ID_User", _userId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (_oldRole == "Client")
                        {
                            string deleteBuyerQuery = "DELETE FROM Buyer WHERE ID_User = @ID_User";
                            using (SqlCommand cmd = new SqlCommand(deleteBuyerQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@ID_User", _userId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // создаём новую связанную запись
                        if (newRole == "Realtor")
                        {
                            string insertRealtorQuery = @"
                                INSERT INTO Realtor (FullName, Contacts, Documents, ID_User)
                                VALUES (@FullName, @Contacts, @Documents, @ID_User)";

                            using (SqlCommand cmd = new SqlCommand(insertRealtorQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@FullName", fullName);
                                cmd.Parameters.AddWithValue("@Contacts", "");
                                cmd.Parameters.AddWithValue("@Documents", "");
                                cmd.Parameters.AddWithValue("@ID_User", _userId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (newRole == "Client")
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
                                cmd.Parameters.AddWithValue("@ID_User", _userId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                MessageBox.Show("Пользователь успешно обновлён.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования пользователя: " + ex.Message,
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