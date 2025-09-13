using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace New_Technologies
{
    public partial class History : Form
    {
        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Romanov221098;Integrated Security=True";
        private string currentSortOrder = "DESC";
        private Timer filterTimer;
        public History()
        {
            InitializeComponent();
            InitializeFilterTimer();
            LoadLoginHistory();
        }

        private void InitializeFilterTimer()
        {
            filterTimer = new Timer();
            filterTimer.Interval = 300;
            filterTimer.Tick += FilterTimer_Tick;
        }
        private void FilterTimer_Tick(object sender, EventArgs e)
        {
            filterTimer.Stop();
            LoadLoginHistory();
        }
        private void LoadLoginHistory()
        {
            string filterLogin = txtFilterLogin.Text.Trim();
            string successFilter = cmbSuccessFilter.SelectedItem?.ToString();

            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                    SELECT 
                        ив.[ДатаВхода] as 'Время',
                        п.[Логин] as 'Логин',
                        CASE WHEN ив.[Успешность] = 1 THEN 'Успешно' ELSE 'Ошибка' END as 'Результат',
                        ив.[ПричинаОшибки] as 'Детали'
                    FROM [ИсторияВходов] ив
                    INNER JOIN [Пользователи] п ON ив.[КодПользователя] = п.[КодПользователя]
                    WHERE (@FilterLogin = '' OR п.[Логин] LIKE '%' + @FilterLogin + '%')
                    AND (@SuccessFilter = '' OR 
                         (@SuccessFilter = 'Успешно' AND ив.[Успешность] = 1) OR 
                         (@SuccessFilter = 'Ошибка' AND ив.[Успешность] = 0))
                    ORDER BY ив.[ДатаВхода] {0}";

                    query = string.Format(query, currentSortOrder);

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FilterLogin", filterLogin);
                        command.Parameters.AddWithValue("@SuccessFilter", successFilter ?? "");

                        var adapter = new SqlDataAdapter(command);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView1.DataSource = dataTable;
                        lblRecordCount.Text = $"Найдено записей: {dataTable.Rows.Count}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки истории: " + ex.Message);
                }
            }
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLoginHistory();
        }
        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtFilterLogin.Text = "";
            cmbSuccessFilter.SelectedIndex = -1;
            LoadLoginHistory();
        }

        private void rbSortAsc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSortAsc.Checked)
            {
                currentSortOrder = "ASC";
                LoadLoginHistory();
            }
        }

        private void rbSortDesc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSortDesc.Checked)
            {
                currentSortOrder = "DESC";
                LoadLoginHistory();
            }
        }

        private void txtFilterLogin_TextChanged(object sender, EventArgs e)
        {

            filterTimer.Stop();
            filterTimer.Start();
        }

        private void cmbSuccessFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLoginHistory();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
