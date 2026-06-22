using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class BuyersWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        public BuyersWindow()
        {
            InitializeComponent();
            _realtorId = 0;
            _fullName = "";
            LoadBuyers();
        }

        public BuyersWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;
            LoadBuyers();
        }

        private void LoadBuyers()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            ID_Buyer,
                            FullName,
                            Contacts,
                            Documents,
                            ID_Realtor,
                            ID_User
                        FROM Buyer
                        ORDER BY ID_Buyer";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        BuyersDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки покупателей: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddBuyerButton_Click(object sender, RoutedEventArgs e)
        {
            AddBuyerWindow addWindow = new AddBuyerWindow();
            addWindow.ShowDialog();
            LoadBuyers();
        }

        private void EditBuyerButton_Click(object sender, RoutedEventArgs e)
        {
            if (BuyersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите покупателя для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)BuyersDataGrid.SelectedItem;

            int buyerId = Convert.ToInt32(row["ID_Buyer"]);
            string fullName = row["FullName"].ToString();
            string contacts = row["Contacts"].ToString();
            string documents = row["Documents"].ToString();
            int realtorId = Convert.ToInt32(row["ID_Realtor"]);

            int? userId = null;
            if (row["ID_User"] != DBNull.Value)
                userId = Convert.ToInt32(row["ID_User"]);

            EditBuyerWindow editWindow = new EditBuyerWindow(buyerId, fullName, contacts, documents, realtorId, userId);
            editWindow.ShowDialog();

            LoadBuyers();
        }

        private void DeleteBuyerButton_Click(object sender, RoutedEventArgs e)
        {
            if (BuyersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите покупателя для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)BuyersDataGrid.SelectedItem;
            int buyerId = Convert.ToInt32(row["ID_Buyer"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранного покупателя?",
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

                    string query = "DELETE FROM Buyer WHERE ID_Buyer = @ID_Buyer";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Buyer", buyerId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadBuyers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления покупателя: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadBuyers();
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
