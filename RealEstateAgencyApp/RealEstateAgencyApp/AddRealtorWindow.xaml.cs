using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class AddRealtorWindow : Window
    {
        public AddRealtorWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string contacts = ContactsTextBox.Text.Trim();
            string documents = DocumentsTextBox.Text.Trim();
            string userIdText = UserIdTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО риэлтора.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            object userIdValue = DBNull.Value;

            if (!string.IsNullOrWhiteSpace(userIdText))
            {
                if (!int.TryParse(userIdText, out int userId))
                {
                    MessageBox.Show("ID пользователя должен быть числом.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                userIdValue = userId;
            }

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Realtor (FullName, Contacts, Documents, ID_User)
                        VALUES (@FullName, @Contacts, @Documents, @ID_User)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Contacts", string.IsNullOrWhiteSpace(contacts) ? (object)DBNull.Value : contacts);
                        command.Parameters.AddWithValue("@Documents", string.IsNullOrWhiteSpace(documents) ? (object)DBNull.Value : documents);
                        command.Parameters.AddWithValue("@ID_User", userIdValue);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Риэлтор успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления риэлтора: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}