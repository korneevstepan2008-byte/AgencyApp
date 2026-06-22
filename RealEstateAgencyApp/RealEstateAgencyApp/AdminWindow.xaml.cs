using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class AdminWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        // Конструктор по умолчанию
        public AdminWindow()
        {
            InitializeComponent();
            _realtorId = 0;
            _fullName = "";
            LoadProperties();
        }

        // Конструктор для входа риэлтора/админа
        public AdminWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;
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
                        SELECT 
                            ID_Property,
                            ID_Realtor,
                            ID_Owner,
                            Area,
                            Price,
                            Address
                        FROM Property
                        ORDER BY ID_Property";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        PropertiesDataGrid.ItemsSource = table.DefaultView;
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

        private void AddPropertyButton_Click(object sender, RoutedEventArgs e)
        {
            AddPropertyWindow addWindow = new AddPropertyWindow(_realtorId);
            addWindow.ShowDialog();
            LoadProperties();
        }

        private void EditPropertyButton_Click(object sender, RoutedEventArgs e)
        {
            if (PropertiesDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите объект для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)PropertiesDataGrid.SelectedItem;

            int propertyId = Convert.ToInt32(row["ID_Property"]);
            int ownerId = Convert.ToInt32(row["ID_Owner"]);
            decimal area = Convert.ToDecimal(row["Area"]);
            decimal price = Convert.ToDecimal(row["Price"]);
            string address = row["Address"].ToString();

            EditPropertyWindow editWindow = new EditPropertyWindow(propertyId, _realtorId, ownerId, area, price, address);
            editWindow.ShowDialog();

            LoadProperties();
        }

        private void DeletePropertyButton_Click(object sender, RoutedEventArgs e)
        {
            if (PropertiesDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите объект для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)PropertiesDataGrid.SelectedItem;
            int propertyId = Convert.ToInt32(row["ID_Property"]);

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранный объект?",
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

                    string query = "DELETE FROM Property WHERE ID_Property = @ID_Property";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID_Property", propertyId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadProperties();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления объекта: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProperties();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void OpenPropertiesTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Уже находимся в окне объектов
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

        private void OpenOwnersTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            OwnersWindow ownersWindow = new OwnersWindow();
            ownersWindow.Show();
            this.Close();
        }
    }
}