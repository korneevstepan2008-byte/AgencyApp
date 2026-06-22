using System;
using System.Data.SqlClient;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class EditViewingWindow : Window
    {
        private int _viewingId;

        public EditViewingWindow(int viewingId, DateTime viewingDate, string result)
        {
            InitializeComponent();

            _viewingId = viewingId;

            ViewingDatePicker.SelectedDate = viewingDate;
            ResultTextBox.Text = result;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewingDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату осмотра.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string result = ResultTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(result))
            {
                MessageBox.Show("Введите результат осмотра.",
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
                        UPDATE Viewing
                        SET ViewingDate = @ViewingDate,
                            Result = @Result
                        WHERE ID_Viewing = @ID_Viewing";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ViewingDate", ViewingDatePicker.SelectedDate.Value);
                        command.Parameters.AddWithValue("@Result", result);
                        command.Parameters.AddWithValue("@ID_Viewing", _viewingId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Осмотр успешно обновлён.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении осмотра: " + ex.Message,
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