using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class AddViewingWindow : Window
    {
        private int _realtorId;

        public AddViewingWindow(int realtorId)
        {
            InitializeComponent();
            _realtorId = realtorId;
            ViewingDatePicker.SelectedDate = DateTime.Today;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(BuyerIdTextBox.Text) ||
                    string.IsNullOrWhiteSpace(PropertyIdTextBox.Text) ||
                    ViewingDatePicker.SelectedDate == null ||
                    string.IsNullOrWhiteSpace(ResultTextBox.Text))
                {
                    MessageBox.Show("Заполните все поля.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                int buyerId = Convert.ToInt32(BuyerIdTextBox.Text.Trim());
                int propertyId = Convert.ToInt32(PropertyIdTextBox.Text.Trim());
                DateTime viewingDate = ViewingDatePicker.SelectedDate.Value;
                string result = ResultTextBox.Text.Trim();

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Viewing (ID_Realtor, ID_Property, ViewingDate, Result, ID_Buyer)
                        VALUES (@ID_Realtor, @ID_Property, @ViewingDate, @Result, @ID_Buyer)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Realtor", _realtorId);
                        command.Parameters.AddWithValue("@ID_Property", propertyId);
                        command.Parameters.AddWithValue("@ViewingDate", viewingDate);
                        command.Parameters.AddWithValue("@Result", result);
                        command.Parameters.AddWithValue("@ID_Buyer", buyerId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Осмотр успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("ID покупателя и ID объекта должны быть числами.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления осмотра: " + ex.Message,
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
