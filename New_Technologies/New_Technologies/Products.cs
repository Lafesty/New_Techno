using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using New_Technologies;

namespace New_Technologies
{
    public partial class Products : Form
    {
        private const string ConnectionString = @"Data Source=ADCLG1;Initial Catalog=Romanov221098;Integrated Security=True";
        private Timer searchTimer;
        private string currentSortOrder = "ASC";

        public Products()
        {
            InitializeComponent();
            InitializeComponents();
            LoadFilterTypes();
            LoadProducts();
        }

        private void InitializeComponents()
        {
            searchTimer = new Timer();
            searchTimer.Interval = 300;
            searchTimer.Tick += (s, e) =>
            {
                searchTimer.Stop();
                LoadProducts();
            };

            rbSortAsc.Checked = true;
        }

        private void LoadProducts()
        {
            var products = FetchProductsFromDatabase();
            DisplayProducts(products);
            lblRecordCount.Text = $"Найдено товаров: {products.Count}";
        }

        private List<Product> FetchProductsFromDatabase()
        {
            var products = new List<Product>();
            string searchText = txtSearch.Text.Trim();
            string filterType = cmbFilterType.SelectedItem?.ToString() ?? "Все";

            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = @"
                    SELECT 
                        tp.[НаименованиеТипа] as ProductType,
                        p.[НаименованиеПродукции] as ProductName,
                        p.[Артикул] as Article,
                        p.[МинимальнаяСтоимость] as Price
                    FROM [Продукция] p
                    INNER JOIN [ТипыПродукции] tp ON p.[КодТипаПродукции] = tp.[КодТипаПродукции]
                    WHERE (@FilterType = 'Все' OR tp.[НаименованиеТипа] = @FilterType)
                    AND (
                        @SearchText = '' OR 
                        tp.[НаименованиеТипа] LIKE '%' + @SearchText + '%' OR
                        p.[НаименованиеПродукции] LIKE '%' + @SearchText + '%' OR
                        p.[Артикул] LIKE '%' + @SearchText + '%'
                    )
                    ORDER BY p.[НаименованиеПродукции] " + currentSortOrder;

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchText", searchText);
                        command.Parameters.AddWithValue("@FilterType", filterType);

                        using (var reader = command.ExecuteReader())
                        {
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
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return products;
        }

        private void LoadFilterTypes()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "SELECT DISTINCT [НаименованиеТипа] FROM [ТипыПродукции] UNION SELECT 'Все' ORDER BY [НаименованиеТипа]";
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            cmbFilterType.Items.Clear();
                            while (reader.Read())
                            {
                                cmbFilterType.Items.Add(reader["НаименованиеТипа"].ToString());
                            }
                            cmbFilterType.SelectedItem = "Все";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов продукции: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayProducts(List<Product> products)
        {
            panelProducts.Controls.Clear();
            panelProducts.AutoScroll = true;

            int y = 10;
            foreach (var product in products)
            {
                var panel = CreateProductCard(product);
                panel.Location = new Point(10, y);
                panelProducts.Controls.Add(panel);
                y += panel.Height + 10;
            }
        }

        private Panel CreateProductCard(Product product)
        {
            var panel = new Panel
            {
                Size = new Size(panelProducts.Width - 40, 100),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            panel.MouseEnter += (s, e) => panel.BackColor = Color.FromArgb(240, 240, 240);
            panel.MouseLeave += (s, e) => panel.BackColor = Color.White;

            var lblType = new Label
            {
                Text = $"Тип: {product.ProductType}",
                Location = new Point(10, 10),
                Font = new Font("Bahnschrift Light SemiCondensed", 9f, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.FromArgb(64, 92, 115)
            };

            var lblName = new Label
            {
                Text = $"Наименование: {product.ProductName}",
                Location = new Point(10, 35),
                Font = new Font("Bahnschrift Light SemiCondensed", 9f),
                AutoSize = true
            };

            var lblArticle = new Label
            {
                Text = $"Артикул: {product.Article}",
                Location = new Point(10, 60),
                Font = new Font("Bahnschrift Light SemiCondensed", 9f),
                AutoSize = true
            };

            var lblPrice = new Label
            {
                Text = $"Цена: {product.Price:N2} ₽",
                Location = new Point(220, 60),
                Font = new Font("Bahnschrift Light SemiCondensed", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(12, 72, 130),
                AutoSize = true
            };

            var btnEdit = new Button
            {
                Text = "✎",
                Size = new Size(35, 25),
                Location = new Point(panel.Width - 120, 60),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Arial", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(187, 220, 250),
                ForeColor = Color.FromArgb(64, 92, 115)
            };

            var btnDelete = new Button
            {
                Text = "🗑️",
                Size = new Size(35, 25),
                Location = new Point(panel.Width - 75, 60),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Arial", 10f),
                BackColor = Color.FromArgb(255, 200, 200),
                ForeColor = Color.Red
            };

            bool isButtonClicked = false;

            btnEdit.Click += (s, e) =>
            {
                isButtonClicked = true;
                OpenEditForm(product);
                isButtonClicked = false;
            };

            btnDelete.Click += (s, e) =>
            {
                isButtonClicked = true;

                if (LoginForm.CurrentUserRole != "Администратор")
                {
                    MessageBox.Show("Удалять товары может только администратор.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    isButtonClicked = false;
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"Вы уверены, что хотите удалить товар:\n\n«{product.ProductName}»?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2
                );

                if (confirmResult == DialogResult.Yes)
                {
                    DeleteProduct(product.ProductName);
                    LoadProducts();
                }

                isButtonClicked = false;
            };

            panel.Click += (s, e) =>
            {
                if (!isButtonClicked) OpenEditForm(product);
            };

            panel.Controls.AddRange(new Control[] { lblType, lblName, lblArticle, lblPrice, btnEdit, btnDelete });
            return panel;
        }

        private void OpenEditForm(Product product)
        {
            if (LoginForm.CurrentUserRole != "Администратор")
            {
                MessageBox.Show("Только администратор может редактировать товары.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new AddEditProduct
            {
                EditingProductName = product.ProductName,
                IsEditMode = true
            };

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void DeleteProduct(string productName)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM [Продукция] WHERE [НаименованиеПродукции] = @ProductName";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductName", productName);
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Товар «{productName}» успешно удалён.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Товар не найден для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void rbSortAsc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSortAsc.Checked)
            {
                currentSortOrder = "ASC";
                LoadProducts();
            }
        }

        private void rbSortDesc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSortDesc.Checked)
            {
                currentSortOrder = "DESC";
                LoadProducts();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterType.SelectedItem = "Все";
            rbSortAsc.Checked = true;
            LoadProducts();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (LoginForm.CurrentUserRole != "Администратор")
            {
                MessageBox.Show("Только администратор может добавлять товары.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new AddEditProduct();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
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