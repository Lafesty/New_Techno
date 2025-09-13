using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace New_Technologies
{
    public partial class AddEditProduct : Form
    {
        private const string ConnectionString = @"Data Source=ADCLG1;Initial Catalog=Romanov221098;Integrated Security=True";

        public bool IsEditMode { get; set; }

        // Используется вместо ProductName, чтобы избежать конфликта с унаследованным свойством Control.ProductName
        public string EditingProductName { get; set; }

        public AddEditProduct()
        {
            InitializeComponent();
            this.Load += AddEditProduct_Load;
        }

        private void AddEditProduct_Load(object sender, EventArgs e)
        {
            LoadProductTypes();

            if (IsEditMode)
            {
                Text = "✎ Редактирование товара";
                btnAction.Text = "Сохранить изменения";
                txtName.ReadOnly = true;

                if (!string.IsNullOrEmpty(EditingProductName))
                {
                    LoadProductData();
                }
                else
                {
                    MessageBox.Show("Не указано имя товара для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
            }
            else
            {
                Text = "➕ Добавление нового товара";
                btnAction.Text = "Добавить товар";
                txtName.ReadOnly = false;
            }
        }

        private void LoadProductTypes()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "SELECT [НаименованиеТипа] FROM [ТипыПродукции] ORDER BY [НаименованиеТипа]";
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            cmbType.Items.Clear();
                            while (reader.Read())
                            {
                                cmbType.Items.Add(reader["НаименованиеТипа"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductData()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = @"SELECT 
                tp.[НаименованиеТипа],
                p.[НаименованиеПродукции],
                p.[Артикул],
                p.[МинимальнаяСтоимость]
            FROM [Продукция] p
            INNER JOIN [ТипыПродукции] tp ON p.[КодТипаПродукции] = tp.[КодТипаПродукции]
            WHERE p.[НаименованиеПродукции] = @ProductName";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductName", EditingProductName);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtName.Text = reader["НаименованиеПродукции"].ToString();
                                txtArticle.Text = reader["Артикул"].ToString();
                                txtPrice.Text = Convert.ToDecimal(reader["МинимальнаяСтоимость"]).ToString("F2");

                                string productType = reader["НаименованиеТипа"].ToString();
                                int index = cmbType.FindStringExact(productType);
                                if (index != -1)
                                {
                                    cmbType.SelectedIndex = index;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товара: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string name = txtName.Text.Trim();
            string typeName = cmbType.SelectedItem.ToString();
            string articleText = txtArticle.Text.Trim();
            string priceText = txtPrice.Text.Trim();

            if (!int.TryParse(articleText, out int article))
            {
                ShowError("Артикул должен быть целым числом.");
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                ShowError("Цена должна быть положительным числом.");
                return;
            }

            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // Получаем ID типа продукции по его названию
                    int typeId = GetProductTypeId(typeName, connection);
                    if (typeId == -1)
                    {
                        ShowError("Не удалось найти выбранный тип продукции.");
                        return;
                    }

                    if (IsEditMode)
                    {
                        // ОБНОВЛЕНИЕ существующего товара
                        string query = @"UPDATE [Продукция] SET
[КодТипаПродукции] = @TypeId, 
[Артикул] = @Article, 
[МинимальнаяСтоимость] = @Price 
WHERE [НаименованиеПродукции] = @OriginalName";

                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@TypeId", typeId);
                            command.Parameters.AddWithValue("@Article", article);
                            command.Parameters.AddWithValue("@Price", price);
                            command.Parameters.AddWithValue("@OriginalName", EditingProductName);

                            int rowsAffected = command.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Товар успешно обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                DialogResult = DialogResult.OK;
                                Close();
                            }
                            else
                            {
                                ShowError("Не удалось обновить товар. Возможно, он был удалён.");
                            }
                        }
                    }
                    else
                    {
                        // ДОБАВЛЕНИЕ нового товара
                        if (ProductNameExists(name, connection))
                        {
                            ShowError("Товар с таким наименованием уже существует.");
                            return;
                        }

                        // Получаем ID типа материала (по умолчанию или первый доступный)
                        int materialId = GetDefaultMaterialId(connection);

                        string query = @"
INSERT INTO [Продукция] 
([КодТипаПродукции], [КодТипаМатериала], [НаименованиеПродукции], [Артикул], [МинимальнаяСтоимость]) 
VALUES (@TypeId, @MaterialId, @Name, @Article, @Price)";

                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@TypeId", typeId);
                            command.Parameters.AddWithValue("@MaterialId", materialId);
                            command.Parameters.AddWithValue("@Name", name);
                            command.Parameters.AddWithValue("@Article", article);
                            command.Parameters.AddWithValue("@Price", price);

                            command.ExecuteNonQuery();
                            MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetDefaultMaterialId(SqlConnection connection)
        {
            string query = "SELECT TOP 1 [КодТипаМатериала] FROM [ТипыМатериалов] ORDER BY [КодТипаМатериала]";
            using (var command = new SqlCommand(query, connection))
            {
                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 1; // Возвращаем 1 если нет записей
            }
        }

        private int GetProductTypeId(string typeName, SqlConnection connection)
        {
            string query = "SELECT [КодТипаПродукции] FROM [ТипыПродукции] WHERE [НаименованиеТипа] = @TypeName";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TypeName", typeName);
                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

        private bool ProductNameExists(string name, SqlConnection connection)
        {
            string query = "SELECT COUNT(1) FROM [Продукция] WHERE [НаименованиеПродукции] = @Name";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", name);
                return (int)command.ExecuteScalar() > 0;
            }
        }

        private bool ValidateInputs()
        {
            if (cmbType.SelectedItem == null)
            {
                ShowError("Выберите тип товара.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowError("Введите наименование товара.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                ShowError("Введите артикул.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                ShowError("Введите цену.");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}