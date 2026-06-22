using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class AddBuyerWindow : Window
    {
        public AddBuyerWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string contacts = ContactsTextBox.Text.Trim();
            string documents = DocumentsTextBox.Text.Trim();
            string realtorIdText = RealtorIdTextBox.Text.Trim();
            string userIdText = UserIdTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО покупателя.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(realtorIdText, out int realtorId))
            {
                MessageBox.Show("ID риэлтора должен быть числом.",
                    "Ошибка",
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
                        INSERT INTO Buyer (FullName, Contacts, Documents, ID_Realtor, ID_User)
                        VALUES (@FullName, @Contacts, @Documents, @ID_Realtor, @ID_User)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Contacts", string.IsNullOrWhiteSpace(contacts) ? (object)DBNull.Value : contacts);
                        command.Parameters.AddWithValue("@Documents", string.IsNullOrWhiteSpace(documents) ? (object)DBNull.Value : documents);
                        command.Parameters.AddWithValue("@ID_Realtor", realtorId);
                        command.Parameters.AddWithValue("@ID_User", userIdValue);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Покупатель успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления покупателя: " + ex.Message,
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