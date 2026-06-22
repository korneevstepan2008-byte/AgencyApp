using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class EditInspectionWindow : Window
    {
        private int _inspectionId;

        public EditInspectionWindow(int inspectionId, DateTime inspectionDate, string result, decimal estimatedPrice)
        {
            InitializeComponent();

            _inspectionId = inspectionId;
            InspectionDatePicker.SelectedDate = inspectionDate;
            ResultTextBox.Text = result;
            EstimatedPriceTextBox.Text = estimatedPrice.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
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
                        UPDATE Inspection
                        SET InspectionDate = @InspectionDate,
                            Result = @Result,
                            EstimatedPrice = @EstimatedPrice
                        WHERE ID_Inspection = @ID_Inspection";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@InspectionDate", InspectionDatePicker.SelectedDate.Value);
                        command.Parameters.AddWithValue("@Result", result);
                        command.Parameters.AddWithValue("@EstimatedPrice", estimatedPrice);
                        command.Parameters.AddWithValue("@ID_Inspection", _inspectionId);

                        command.ExecuteNonQuery();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления инспекции: " + ex.Message,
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