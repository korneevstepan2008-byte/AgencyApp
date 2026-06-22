using Microsoft.Win32;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;

namespace RealEstateAgencyApp
{
    public partial class AddContractWindow : Window
    {
        private string _selectedPdfPath = "";

        public AddContractWindow()
        {
            InitializeComponent();

            LoadBuyers();
            LoadProperties();
            LoadOwners();
            LoadRealtors();
        }

        private void LoadBuyers()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT ID_Buyer, FullName FROM Buyer ORDER BY FullName";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    BuyerComboBox.ItemsSource = table.DefaultView;
                    BuyerComboBox.DisplayMemberPath = "FullName";
                    BuyerComboBox.SelectedValuePath = "ID_Buyer";
                }
            }
        }

        private void LoadProperties()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT ID_Property, Address FROM Property ORDER BY Address";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    PropertyComboBox.ItemsSource = table.DefaultView;
                    PropertyComboBox.DisplayMemberPath = "Address";
                    PropertyComboBox.SelectedValuePath = "ID_Property";
                }
            }
        }

        private void LoadOwners()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT ID_Owner, FullName FROM Owner ORDER BY FullName";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    OwnerComboBox.ItemsSource = table.DefaultView;
                    OwnerComboBox.DisplayMemberPath = "FullName";
                    OwnerComboBox.SelectedValuePath = "ID_Owner";
                }
            }
        }

        private void LoadRealtors()
        {
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT ID_Realtor, FullName FROM Realtor ORDER BY FullName";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    RealtorComboBox.ItemsSource = table.DefaultView;
                    RealtorComboBox.DisplayMemberPath = "FullName";
                    RealtorComboBox.SelectedValuePath = "ID_Realtor";
                }
            }
        }

        private void SelectPdfButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Выберите PDF-файл договора"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedPdfPath = dialog.FileName;
                PdfPathTextBox.Text = _selectedPdfPath;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (BuyerComboBox.SelectedValue == null ||
                PropertyComboBox.SelectedValue == null ||
                OwnerComboBox.SelectedValue == null ||
                RealtorComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(CommissionTextBox.Text, out decimal commission))
            {
                MessageBox.Show("Введите корректную комиссию.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                string finalPdfValue = "";

                if (!string.IsNullOrWhiteSpace(_selectedPdfPath))
                {
                    string contractsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Contracts");

                    if (!Directory.Exists(contractsFolder))
                        Directory.CreateDirectory(contractsFolder);

                    string fileName = Path.GetFileName(_selectedPdfPath);
                    string destinationPath = Path.Combine(contractsFolder, fileName);

                    File.Copy(_selectedPdfPath, destinationPath, true);

                    finalPdfValue = destinationPath;
                }

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Contract
                        (
                            ID_Buyer,
                            ID_Property,
                            ID_Owner,
                            ID_Realtor,
                            RealtorCommission,
                            ContractScan
                        )
                        VALUES
                        (
                            @ID_Buyer,
                            @ID_Property,
                            @ID_Owner,
                            @ID_Realtor,
                            @RealtorCommission,
                            @ContractScan
                        )";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Buyer", BuyerComboBox.SelectedValue);
                        command.Parameters.AddWithValue("@ID_Property", PropertyComboBox.SelectedValue);
                        command.Parameters.AddWithValue("@ID_Owner", OwnerComboBox.SelectedValue);
                        command.Parameters.AddWithValue("@ID_Realtor", RealtorComboBox.SelectedValue);
                        command.Parameters.AddWithValue("@RealtorCommission", commission);

                        if (string.IsNullOrWhiteSpace(finalPdfValue))
                            command.Parameters.AddWithValue("@ContractScan", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@ContractScan", finalPdfValue);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Контракт успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления контракта: " + ex.Message,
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