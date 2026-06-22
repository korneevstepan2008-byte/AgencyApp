using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class RealtorInspectionsWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        public RealtorInspectionsWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;
            LoadInspections();
        }

        private void LoadInspections()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    i.ID_Inspection,
                    i.InspectionDate,
                    p.Address AS PropertyAddress,
                    i.Result,
                    i.EstimatedPrice
                FROM Inspection i
                INNER JOIN Property p ON i.ID_Property = p.ID_Property
                ORDER BY i.InspectionDate DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        InspectionsDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки инспекций: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddInspectionButton_Click(object sender, RoutedEventArgs e)
        {
            AddInspectionWindow addWindow = new AddInspectionWindow(_realtorId);
            addWindow.ShowDialog();
            LoadInspections();
        }

        private void EditInspectionButton_Click(object sender, RoutedEventArgs e)
        {
            if (InspectionsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите инспекцию для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)InspectionsDataGrid.SelectedItem;

            int inspectionId = Convert.ToInt32(row["ID_Inspection"]);
            DateTime inspectionDate = Convert.ToDateTime(row["InspectionDate"]);
            string result = row["Result"].ToString();
            decimal estimatedPrice = Convert.ToDecimal(row["EstimatedPrice"]);

            EditInspectionWindow editWindow = new EditInspectionWindow(
                inspectionId,
                inspectionDate,
                result,
                estimatedPrice);

            editWindow.ShowDialog();
            LoadInspections();
        }

        private void DeleteInspectionButton_Click(object sender, RoutedEventArgs e)
        {
            if (InspectionsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите инспекцию для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)InspectionsDataGrid.SelectedItem;
            int inspectionId = Convert.ToInt32(row["ID_Inspection"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранную инспекцию?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM Inspection WHERE ID_Inspection = @ID_Inspection";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Inspection", inspectionId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadInspections();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления инспекции: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadInspections();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(_realtorId, _fullName);
            adminWindow.Show();
            this.Close();
        }

        private void ObjectsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(_realtorId, _fullName);
            adminWindow.Show();
            this.Close();
        }

        private void ViewingsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorViewingsWindow viewingsWindow = new RealtorViewingsWindow(_realtorId, _fullName);
            viewingsWindow.Show();
            this.Close();
        }

        private void ContractsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorContractsWindow contractsWindow = new RealtorContractsWindow(_realtorId, _fullName);
            contractsWindow.Show();
            this.Close();
        }

        private void OpenUsersTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UsersWindow usersWindow = new UsersWindow(_realtorId, _fullName);
            usersWindow.Show();
            this.Close();
        }

        private void OpenRealtorsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorsWindow realtorsWindow = new RealtorsWindow(_realtorId, _fullName);
            realtorsWindow.Show();
            this.Close();
        }

        private void OpenBuyersTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            BuyersWindow buyersWindow = new BuyersWindow(_realtorId, _fullName);
            buyersWindow.Show();
            this.Close();
        }

        private void OpenOwnersTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            OwnersWindow ownersWindow = new OwnersWindow();
            ownersWindow.Show();
            this.Close();
        }
    }
}