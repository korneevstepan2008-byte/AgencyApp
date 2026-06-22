using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class EditOwnerWindow : Window
    {
        private readonly int _ownerId;

        public EditOwnerWindow(int ownerId, string fullName, string contacts, string documents)
        {
            InitializeComponent();

            _ownerId = ownerId;
            FullNameTextBox.Text = fullName;
            ContactsTextBox.Text = contacts;
            DocumentsTextBox.Text = documents;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string contacts = ContactsTextBox.Text.Trim();
            string documents = DocumentsTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(contacts) ||
                string.IsNullOrWhiteSpace(documents))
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

                    string query = @"
                        UPDATE Owner
                        SET FullName = @FullName,
                            Contacts = @Contacts,
                            Documents = @Documents
                        WHERE ID_Owner = @ID_Owner";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Contacts", contacts);
                        command.Parameters.AddWithValue("@Documents", documents);
                        command.Parameters.AddWithValue("@ID_Owner", _ownerId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные собственника успешно обновлены.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования собственника: " + ex.Message,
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