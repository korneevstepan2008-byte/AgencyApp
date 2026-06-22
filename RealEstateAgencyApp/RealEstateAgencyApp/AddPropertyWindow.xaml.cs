using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class AddPropertyWindow : Window
    {
        private int _realtorId;

        public AddPropertyWindow(int realtorId)
        {
            InitializeComponent();
            _realtorId = realtorId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(OwnerIdTextBox.Text) ||
                    string.IsNullOrWhiteSpace(AreaTextBox.Text) ||
                    string.IsNullOrWhiteSpace(PriceTextBox.Text) ||
                    string.IsNullOrWhiteSpace(AddressTextBox.Text))
                {
                    MessageBox.Show("Заполните все поля.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                int ownerId = Convert.ToInt32(OwnerIdTextBox.Text);
                decimal area = Convert.ToDecimal(AreaTextBox.Text);
                decimal price = Convert.ToDecimal(PriceTextBox.Text);
                string address = AddressTextBox.Text.Trim();

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Property (ID_Realtor, ID_Owner, Area, Price, Address)
                        VALUES (@ID_Realtor, @ID_Owner, @Area, @Price, @Address)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Realtor", _realtorId);
                        command.Parameters.AddWithValue("@ID_Owner", ownerId);
                        command.Parameters.AddWithValue("@Area", area);
                        command.Parameters.AddWithValue("@Price", price);
                        command.Parameters.AddWithValue("@Address", address);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Объект успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте формат введённых данных.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении объекта: " + ex.Message,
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