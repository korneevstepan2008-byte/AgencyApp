using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class RealtorContractsWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        public RealtorContractsWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;

            LoadContracts();
        }

        private void LoadContracts()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            c.ID_Contract,
                            c.ID_Buyer,
                            c.ID_Property,
                            c.ID_Owner,
                            c.ID_Realtor,
                            b.FullName AS BuyerFullName,
                            p.Address AS PropertyAddress,
                            o.FullName AS OwnerFullName,
                            c.RealtorCommission,
                            c.ContractScan
                        FROM Contract c
                        INNER JOIN Buyer b ON c.ID_Buyer = b.ID_Buyer
                        INNER JOIN Property p ON c.ID_Property = p.ID_Property
                        INNER JOIN Owner o ON c.ID_Owner = o.ID_Owner
                        ORDER BY c.ID_Contract";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        ContractsDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки контрактов: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddContractButton_Click(object sender, RoutedEventArgs e)
        {
            AddContractWindow addWindow = new AddContractWindow();
            addWindow.ShowDialog();
            LoadContracts();
        }

        private void EditContractButton_Click(object sender, RoutedEventArgs e)
        {
            if (ContractsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите контракт для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)ContractsDataGrid.SelectedItem;

            int contractId = Convert.ToInt32(row["ID_Contract"]);
            int buyerId = Convert.ToInt32(row["ID_Buyer"]);
            int propertyId = Convert.ToInt32(row["ID_Property"]);
            int ownerId = Convert.ToInt32(row["ID_Owner"]);
            int realtorId = Convert.ToInt32(row["ID_Realtor"]);
            decimal realtorCommission = Convert.ToDecimal(row["RealtorCommission"]);
            string contractScan = row["ContractScan"]?.ToString() ?? "";

            EditContractWindow editWindow = new EditContractWindow(
                contractId,
                buyerId,
                propertyId,
                ownerId,
                realtorId,
                realtorCommission,
                contractScan);

            editWindow.ShowDialog();
            LoadContracts();
        }

        private void DeleteContractButton_Click(object sender, RoutedEventArgs e)
        {
            if (ContractsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите контракт для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)ContractsDataGrid.SelectedItem;
            int contractId = Convert.ToInt32(row["ID_Contract"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранный контракт?",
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

                    string query = "DELETE FROM Contract WHERE ID_Contract = @ID_Contract";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Contract", contractId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadContracts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления контракта: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OpenPdfButton_Click(object sender, RoutedEventArgs e)
        {
            if (ContractsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите контракт.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)ContractsDataGrid.SelectedItem;
            string contractScan = row["ContractScan"]?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(contractScan))
            {
                MessageBox.Show("Для этого контракта не указан PDF-файл.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                string fullPath = contractScan;

                if (!Path.IsPathRooted(fullPath))
                    fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, contractScan);

                if (!File.Exists(fullPath))
                {
                    MessageBox.Show("Файл не найден:\n" + fullPath,
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия PDF: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadContracts();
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

        private void InspectionsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RealtorInspectionsWindow inspectionsWindow = new RealtorInspectionsWindow(_realtorId, _fullName);
            inspectionsWindow.Show();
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
