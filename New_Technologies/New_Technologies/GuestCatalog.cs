using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace New_Technologies
{
    public partial class GuestCatalog : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Romanov221098;Integrated Security=True";

        public GuestCatalog()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
                           tp.[НаименованиеТипа] as ProductType,
                           p.[НаименованиеПродукции] as ProductName, 
                           p.[Артикул] as Article, 
                           p.[МинимальнаяСтоимость] as Price
                       FROM [Продукция] p
                       INNER JOIN [ТипыПродукции] tp ON p.[КодТипаПродукции] = tp.[КодТипаПродукции]
                       ORDER BY tp.[НаименованиеТипа], p.[НаименованиеПродукции]";

                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        var products = new List<Product>();

                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                ProductType = reader["ProductType"].ToString(),
                                ProductName = reader["ProductName"].ToString(),
                                Article = reader["Article"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"])
                            });
                        }

                        DisplayProducts(products);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void DisplayProducts(List<Product> products)
        {
            panelProducts.Controls.Clear();

            int yPosition = 10;

            foreach (var product in products)
            {
                var productPanel = CreateProductPanel(product);
                productPanel.Location = new Point(10, yPosition);
                panelProducts.Controls.Add(productPanel);

                yPosition += productPanel.Height + 10;
            }
        }

        private Panel CreateProductPanel(Product product)
        {
            var panel = new Panel
            {
                Size = new Size(panelProducts.Width - 40, 80),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            var lblTypeName = new Label
            {
                Text = $"Тип: {product.ProductType}\nНаименование: {product.ProductName}",
                Location = new Point(10, 10),
                Size = new Size(400, 30),
                Font = new Font("Microsoft Sans Serif", 8f)
            };

            var lblArticle = new Label
            {
                Text = $"Артикул: {product.Article}",
                Location = new Point(10, 45),
                Size = new Size(200, 15),
                Font = new Font("Microsoft Sans Serif", 8f)
            };

            var lblPrice = new Label
            {
                Text = $"Цена: {product.Price:N2} р",
                Location = new Point(220, 45),
                Size = new Size(200, 15),
                Font = new Font("Microsoft Sans Serif", 8f),
                ForeColor = Color.Blue
            };

            panel.Controls.AddRange(new Control[]
            {
                lblTypeName,
                lblArticle,
                lblPrice
            });

            return panel;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        public class Product
        {
            public string ProductType { get; set; }
            public string ProductName { get; set; }
            public string Article { get; set; }
            public decimal Price { get; set; }
        }
    }
}