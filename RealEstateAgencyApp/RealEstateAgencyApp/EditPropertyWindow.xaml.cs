using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class EditPropertyWindow : Window
    {
        private readonly int _propertyId;

        public EditPropertyWindow(int propertyId, int realtorId, int ownerId, decimal area, decimal price, string address)
        {
            InitializeComponent();

            _propertyId = propertyId;

            RealtorIdTextBox.Text = realtorId.ToString();
            OwnerIdTextBox.Text = ownerId.ToString();
            AreaTextBox.Text = area.ToString();
            PriceTextBox.Text = price.ToString();
            AddressTextBox.Text = address;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RealtorIdTextBox.Text) ||
                    string.IsNullOrWhiteSpace(OwnerIdTextBox.Text) ||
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

                int realtorId = Convert.ToInt32(RealtorIdTextBox.Text);
                int ownerId = Convert.ToInt32(OwnerIdTextBox.Text);
                decimal area = Convert.ToDecimal(AreaTextBox.Text);
                decimal price = Convert.ToDecimal(PriceTextBox.Text);
                string address = AddressTextBox.Text.Trim();

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Property
                        SET ID_Realtor = @RealtorId,
                            ID_Owner = @OwnerId,
                            Area = @Area,
                            Price = @Price,
                            Address = @Address
                        WHERE ID_Property = @PropertyId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RealtorId", realtorId);
                        command.Parameters.AddWithValue("@OwnerId", ownerId);
                        command.Parameters.AddWithValue("@Area", area);
                        command.Parameters.AddWithValue("@Price", price);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@PropertyId", _propertyId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Объект успешно обновлён!",
                                "Успех",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте формат числовых полей.",
                                "Ошибка ввода",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении объекта:\n" + ex.Message,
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
