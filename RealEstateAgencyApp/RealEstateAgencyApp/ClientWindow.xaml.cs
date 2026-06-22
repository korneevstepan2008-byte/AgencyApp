using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace RealEstateAgencyApp
{
    public partial class ClientWindow : Window
    {
        private int currentUserId;
        private string currentUserName;

        public ClientWindow(int userId, string fullName)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserName = fullName;
            LoadProperties();
        }

        private void LoadProperties()
        {
            try
            {
                List<PropertyItem> properties = new List<PropertyItem>();

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            ID_Property,
                            Address,
                            Area,
                            Price
                        FROM Property
                        ORDER BY ID_Property";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            properties.Add(new PropertyItem
                            {
                                Number = reader["ID_Property"].ToString(),
                                Address = reader["Address"].ToString(),
                                Area = reader["Area"].ToString() + " кв.м.",
                                Price = string.Format("{0:N0}", Convert.ToDecimal(reader["Price"]))
                                            .Replace(",", " ")
                            });
                        }
                    }
                }

                PropertiesDataGrid.ItemsSource = properties;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке каталога:\n" + ex.Message,
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void ViewingsTextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ClientViewingsWindow viewingsWindow = new ClientViewingsWindow(currentUserId, currentUserName);
            viewingsWindow.Show();
            Close();
        }
    }

    public class PropertyItem
    {
        public string Number { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public string Price { get; set; }
    }
}