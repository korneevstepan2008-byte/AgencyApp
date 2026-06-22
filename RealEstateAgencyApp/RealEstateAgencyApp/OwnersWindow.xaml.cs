using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class OwnersWindow : Window
    {
        public OwnersWindow()
        {
            InitializeComponent();
            LoadOwners();
        }

        private void LoadOwners()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            ID_Owner,
                            FullName,
                            Contacts,
                            Documents
                        FROM Owner
                        ORDER BY ID_Owner";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        OwnersDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки собственников: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddOwnerButton_Click(object sender, RoutedEventArgs e)
        {
            AddOwnerWindow addWindow = new AddOwnerWindow();
            addWindow.ShowDialog();
            LoadOwners();
        }

        private void EditOwnerButton_Click(object sender, RoutedEventArgs e)
        {
            if (OwnersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите собственника для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)OwnersDataGrid.SelectedItem;

            int ownerId = Convert.ToInt32(row["ID_Owner"]);
            string fullName = row["FullName"].ToString();
            string contacts = row["Contacts"].ToString();
            string documents = row["Documents"].ToString();

            EditOwnerWindow editWindow = new EditOwnerWindow(ownerId, fullName, contacts, documents);
            editWindow.ShowDialog();

            LoadOwners();
        }

        private void DeleteOwnerButton_Click(object sender, RoutedEventArgs e)
        {
            if (OwnersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите собственника для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)OwnersDataGrid.SelectedItem;
            int ownerId = Convert.ToInt32(row["ID_Owner"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранного собственника?",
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

                    string query = "DELETE FROM Owner WHERE ID_Owner = @ID_Owner";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Owner", ownerId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadOwners();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления собственника: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOwners();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Close();
        }

        private void OpenPropertiesTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Close();
        }

        private void OpenViewingsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorViewingsWindow viewingsWindow = new RealtorViewingsWindow(0, "");
            viewingsWindow.Show();
            this.Close();
        }

        private void OpenInspectionsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorInspectionsWindow inspectionsWindow = new RealtorInspectionsWindow(0, "");
            inspectionsWindow.Show();
            this.Close();
        }

        private void OpenContractsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorContractsWindow contractsWindow = new RealtorContractsWindow(0, "");
            contractsWindow.Show();
            this.Close();
        }

        private void OpenUsersTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UsersWindow usersWindow = new UsersWindow();
            usersWindow.Show();
            this.Close();
        }

        private void OpenRealtorsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorsWindow realtorsWindow = new RealtorsWindow();
            realtorsWindow.Show();
            this.Close();
        }

        private void OpenBuyersTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            BuyersWindow buyersWindow = new BuyersWindow();
            buyersWindow.Show();
            this.Close();
        }
    }
}