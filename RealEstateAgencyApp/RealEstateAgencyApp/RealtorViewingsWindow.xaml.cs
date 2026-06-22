using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class RealtorViewingsWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        public RealtorViewingsWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;

            LoadViewings();
        }

        private void LoadViewings()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            v.ID_Viewing,
                            v.ViewingDate,
                            b.FullName AS BuyerFullName,
                            p.Address AS PropertyAddress,
                            v.Result
                        FROM Viewing v
                        INNER JOIN Buyer b ON v.ID_Buyer = b.ID_Buyer
                        INNER JOIN Property p ON v.ID_Property = p.ID_Property
                        ORDER BY v.ViewingDate DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        ViewingsDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки осмотров: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddViewingButton_Click(object sender, RoutedEventArgs e)
        {
            AddViewingWindow addWindow = new AddViewingWindow(_realtorId);
            addWindow.ShowDialog();
            LoadViewings();
        }

        private void EditViewingButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewingsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите осмотр для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)ViewingsDataGrid.SelectedItem;

            int viewingId = Convert.ToInt32(row["ID_Viewing"]);
            DateTime viewingDate = Convert.ToDateTime(row["ViewingDate"]);
            string result = row["Result"].ToString();

            EditViewingWindow editWindow = new EditViewingWindow(viewingId, viewingDate, result);
            editWindow.ShowDialog();

            LoadViewings();
        }

        private void DeleteViewingButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewingsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите осмотр для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)ViewingsDataGrid.SelectedItem;
            int viewingId = Convert.ToInt32(row["ID_Viewing"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранный осмотр?",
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

                    string query = "DELETE FROM Viewing WHERE ID_Viewing = @ID_Viewing";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Viewing", viewingId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadViewings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления осмотра: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadViewings();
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
            // Уже находимся в окне осмотров
        }
        private void InspectionsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorInspectionsWindow inspectionsWindow = new RealtorInspectionsWindow(_realtorId, _fullName);
            inspectionsWindow.Show();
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