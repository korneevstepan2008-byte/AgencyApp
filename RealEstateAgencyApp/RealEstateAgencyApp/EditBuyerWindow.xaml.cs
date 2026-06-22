using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class EditBuyerWindow : Window
    {
        private int _buyerId;

        public EditBuyerWindow(int buyerId, string fullName, string contacts, string documents, int realtorId, int? userId)
        {
            InitializeComponent();

            _buyerId = buyerId;

            FullNameTextBox.Text = fullName;
            ContactsTextBox.Text = contacts;
            DocumentsTextBox.Text = documents;
            RealtorIdTextBox.Text = realtorId.ToString();
            UserIdTextBox.Text = userId.HasValue ? userId.Value.ToString() : "";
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
                        UPDATE Buyer
                        SET FullName = @FullName,
                            Contacts = @Contacts,
                            Documents = @Documents,
                            ID_Realtor = @ID_Realtor,
                            ID_User = @ID_User
                        WHERE ID_Buyer = @ID_Buyer";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Contacts", string.IsNullOrWhiteSpace(contacts) ? (object)DBNull.Value : contacts);
                        command.Parameters.AddWithValue("@Documents", string.IsNullOrWhiteSpace(documents) ? (object)DBNull.Value : documents);
                        command.Parameters.AddWithValue("@ID_Realtor", realtorId);
                        command.Parameters.AddWithValue("@ID_User", userIdValue);
                        command.Parameters.AddWithValue("@ID_Buyer", _buyerId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные покупателя успешно обновлены.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования покупателя: " + ex.Message,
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