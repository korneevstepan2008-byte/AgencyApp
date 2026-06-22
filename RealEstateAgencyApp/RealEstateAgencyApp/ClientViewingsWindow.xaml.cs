using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class ClientViewingsWindow : Window
    {
        private int currentUserId;
        private string currentUserName;

        public ClientViewingsWindow(int userId, string fullName)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserName = fullName;
            LoadViewings();
        }

        private void LoadViewings()
        {
            try
            {
                List<ViewingInfo> viewings = new List<ViewingInfo>();

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            r.FullName AS RealtorName,
                            p.Address AS PropertyAddress,
                            v.ViewingDate,
                            v.Result
                        FROM Viewing v
                        INNER JOIN Realtor r ON v.ID_Realtor = r.ID_Realtor
                        INNER JOIN Property p ON v.ID_Property = p.ID_Property
                        WHERE v.ID_User = @UserId
                        ORDER BY v.ViewingDate";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", currentUserId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                viewings.Add(new ViewingInfo
                                {
                                    RealtorName = reader["RealtorName"].ToString(),
                                    PropertyAddress = reader["PropertyAddress"].ToString(),
                                    ViewingDate = Convert.ToDateTime(reader["ViewingDate"]).ToString("dd.MM.yyyy"),
                                    Result = reader["Result"].ToString()
                                });
                            }
                        }
                    }
                }

                ViewingsDataGrid.ItemsSource = viewings;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке осмотров:\n" + ex.Message,
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ClientWindow clientWindow = new ClientWindow(currentUserId, currentUserName);
            clientWindow.Show();
            Close();
        }

        private void CatalogTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientWindow clientWindow = new ClientWindow(currentUserId, currentUserName);
            clientWindow.Show();
            Close();
        }
    }

    public class ViewingInfo
    {
        public string RealtorName { get; set; }
        public string PropertyAddress { get; set; }
        public string ViewingDate { get; set; }
        public string Result { get; set; }
    }
}