using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class UsersWindow : Window
    {
        private int _realtorId;
        private string _fullName;

        public UsersWindow()
        {
            InitializeComponent();
            _realtorId = 0;
            _fullName = "";
            LoadUsers();
        }

        public UsersWindow(int realtorId, string fullName)
        {
            InitializeComponent();
            _realtorId = realtorId;
            _fullName = fullName;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            ID_User,
                            FullName,
                            Login,
                            Password,
                            Role
                        FROM Users
                        ORDER BY ID_User";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        UsersDataGrid.ItemsSource = table.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            AddUserWindow addWindow = new AddUserWindow();
            addWindow.ShowDialog();
            LoadUsers();
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)UsersDataGrid.SelectedItem;

            int userId = Convert.ToInt32(row["ID_User"]);
            string fullName = row["FullName"].ToString();
            string login = row["Login"].ToString();
            string password = row["Password"].ToString();
            string role = row["Role"].ToString();

            EditUserWindow editWindow = new EditUserWindow(userId, fullName, login, password, role);
            editWindow.ShowDialog();

            LoadUsers();
        }

        private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)UsersDataGrid.SelectedItem;
            int userId = Convert.ToInt32(row["ID_User"]);
            string role = row["Role"].ToString();

            if (userId == 1)
            {
                MessageBox.Show("Системного администратора удалять нельзя.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранного пользователя?",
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

                    // сначала удаляем из связанных таблиц
                    if (role == "Realtor")
                    {
                        string deleteRealtorQuery = "DELETE FROM Realtor WHERE ID_User = @ID_User";
                        using (SqlCommand cmd = new SqlCommand(deleteRealtorQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@ID_User", userId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (role == "Client")
                    {
                        string deleteBuyerQuery = "DELETE FROM Buyer WHERE ID_User = @ID_User";
                        using (SqlCommand cmd = new SqlCommand(deleteBuyerQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@ID_User", userId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // потом удаляем из Users
                    string deleteUserQuery = "DELETE FROM Users WHERE ID_User = @ID_User";
                    using (SqlCommand command = new SqlCommand(deleteUserQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ID_User", userId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления пользователя: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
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