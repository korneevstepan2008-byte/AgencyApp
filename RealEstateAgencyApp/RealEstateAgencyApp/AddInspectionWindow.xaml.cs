using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class AddInspectionWindow : Window
    {
        private int _realtorId;

        public AddInspectionWindow(int realtorId)
        {
            InitializeComponent();
            _realtorId = realtorId;
            LoadProperties();
        }

        private void LoadProperties()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ID_Property, Address
                        FROM Property
                        ORDER BY Address";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        PropertyComboBox.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки объектов: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (PropertyComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите объект недвижимости.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (InspectionDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату инспекции.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string result = ResultTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(result))
            {
                MessageBox.Show("Введите результат инспекции.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(EstimatedPriceTextBox.Text.Trim(), out decimal estimatedPrice))
            {
                MessageBox.Show("Введите корректную оценочную стоимость.",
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
                        INSERT INTO Inspection (ID_Realtor, ID_Property, InspectionDate, Result, EstimatedPrice)
                        VALUES (@ID_Realtor, @ID_Property, @InspectionDate, @Result, @EstimatedPrice)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Realtor", _realtorId);
                        command.Parameters.AddWithValue("@ID_Property", PropertyComboBox.SelectedValue);
                        command.Parameters.AddWithValue("@InspectionDate", InspectionDatePicker.SelectedDate.Value);
                        command.Parameters.AddWithValue("@Result", result);
                        command.Parameters.AddWithValue("@EstimatedPrice", estimatedPrice);

                        command.ExecuteNonQuery();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления инспекции: " + ex.Message,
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