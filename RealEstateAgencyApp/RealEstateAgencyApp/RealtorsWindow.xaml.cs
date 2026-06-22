using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class RealtorsWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        public RealtorsWindow()
        {
            InitializeComponent();
            _realtorId = 0;
            _fullName = "";
            LoadRealtors();
        }

        public RealtorsWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;
            LoadRealtors();
        }

        private void LoadRealtors()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            ID_Realtor,
                            FullName,
                            Contacts,
                            Documents,
                            ID_User
                        FROM Realtor
                        ORDER BY ID_Realtor";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        RealtorsDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки риэлторов: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddRealtorButton_Click(object sender, RoutedEventArgs e)
        {
            AddRealtorWindow addWindow = new AddRealtorWindow();
            addWindow.ShowDialog();
            LoadRealtors();
        }

        private void EditRealtorButton_Click(object sender, RoutedEventArgs e)
        {
            if (RealtorsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите риэлтора для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)RealtorsDataGrid.SelectedItem;

            int realtorId = Convert.ToInt32(row["ID_Realtor"]);
            string fullName = row["FullName"].ToString();
            string contacts = row["Contacts"].ToString();
            string documents = row["Documents"].ToString();

            int? userId = null;
            if (row["ID_User"] != DBNull.Value)
                userId = Convert.ToInt32(row["ID_User"]);

            EditRealtorWindow editWindow = new EditRealtorWindow(realtorId, fullName, contacts, documents, userId);
            editWindow.ShowDialog();

            LoadRealtors();
        }

        private void DeleteRealtorButton_Click(object sender, RoutedEventArgs e)
        {
            if (RealtorsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите риэлтора для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)RealtorsDataGrid.SelectedItem;
            int realtorId = Convert.ToInt32(row["ID_Realtor"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранного риэлтора?",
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

                    string query = "DELETE FROM Realtor WHERE ID_Realtor = @ID_Realtor";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Realtor", realtorId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadRealtors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления риэлтора: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadRealtors();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(_realtorId, _fullName);
            adminWindow.Show();
            this.Close();
        }

        private void OpenPropertiesTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow(_realtorId, _fullName);
            adminWindow.Show();
            this.Close();
        }

        private void OpenViewingsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorViewingsWindow viewingsWindow = new RealtorViewingsWindow(_realtorId, _fullName);
            viewingsWindow.Show();
            this.Close();
        }

        private void OpenInspectionsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorInspectionsWindow inspectionsWindow = new RealtorInspectionsWindow(_realtorId, _fullName);
            inspectionsWindow.Show();
            this.Close();
        }

        private void OpenContractsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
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