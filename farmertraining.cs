using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace farmer__s_registration_system
{
    public partial class farmer_s_training : Form
    {
        private readonly string _connectionString =
            "Data Source=VALENTINO;Initial Catalog=farmerregistrationsystem;Integrated Security=True";

        public farmer_s_training()
        {
            InitializeComponent();
        }

        private void LoadTrainingsGrid()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Viewfarmertaining ORDER BY IDfarmertraining DESC", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void LoadFarmersGrid(string nameFilter = "")
        {
            string query = string.IsNullOrWhiteSpace(nameFilter)
                ? "SELECT * FROM ViewFarmer ORDER BY idfarmer DESC"
                : "SELECT * FROM ViewFarmer WHERE fullname LIKE @fullname ORDER BY idfarmer DESC";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (!string.IsNullOrWhiteSpace(nameFilter))
                {
                    cmd.Parameters.Add("@fullname", SqlDbType.VarChar, 200).Value = $"%{nameFilter}%";
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void LoadProvinces()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT IdProvince, ProvinceName FROM Province ORDER BY IdProvince DESC", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                province.DisplayMember = "ProvinceName";
                province.ValueMember = "IdProvince";
                province.DataSource = dt;
            }
        }

        private void LoadTrainingDropdown()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT IdTraining, TrainingName FROM Training ORDER BY IdTraining DESC", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                trainingid.DisplayMember = "TrainingName";
                trainingid.ValueMember = "IdTraining";
                trainingid.DataSource = dt;
            }
        }

        private void farmer_s_training_Load(object sender, EventArgs e)
        {
            try
            {
                LoadTrainingsGrid();
                LoadFarmersGrid();
                LoadProvinces();
                LoadTrainingDropdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading form data:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            farmertainingid.Text = row.Cells["IDfarmertraining"].Value?.ToString() ?? string.Empty;
            textBox3.Text = row.Cells["idfarmer"].Value?.ToString() ?? string.Empty;
            textBox2.Text = row.Cells["fullname"].Value?.ToString() ?? string.Empty;

            if (row.Cells["trainingid"].Value != null && row.Cells["trainingid"].Value != DBNull.Value)
                trainingid.SelectedValue = row.Cells["trainingid"].Value;

            trainingdate.Text = row.Cells["trainingdate"].Value?.ToString() ?? string.Empty;

            if (row.Cells["IdProvince"].Value != null && row.Cells["IdProvince"].Value != DBNull.Value)
                province.SelectedValue = row.Cells["IdProvince"].Value;

            if (row.Cells["IdDistrict"].Value != null && row.Cells["IdDistrict"].Value != DBNull.Value)
                district.SelectedValue = row.Cells["IdDistrict"].Value;

            if (row.Cells["IdSector"].Value != null && row.Cells["IdSector"].Value != DBNull.Value)
                sector.SelectedValue = row.Cells["IdSector"].Value;

            if (row.Cells["IdCell"].Value != null && row.Cells["IdCell"].Value != DBNull.Value)
                cell.SelectedValue = row.Cells["IdCell"].Value;

            if (row.Cells["IdVillage"].Value != null && row.Cells["IdVillage"].Value != DBNull.Value)
                village.SelectedValue = row.Cells["IdVillage"].Value;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                string pickupdate = $"{trainingdate.Value.Month}/{trainingdate.Value.Day}/{trainingdate.Value.Year}";
                string str = $"Exec farmertrainingprocedure'{textBox3.Text}','{trainingid.SelectedValue}','{pickupdate}','{village.SelectedValue}'";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(str, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                textBox2.Text = string.Empty;
                trainingid.SelectedIndex = -1;
                village.SelectedIndex = -1;
                LoadTrainingsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving training:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string pickupdate = $"{trainingdate.Value.Month}/{trainingdate.Value.Day}/{trainingdate.Value.Year}";
                string str = $"Exec farmertrainingupdate'{farmertainingid.Text}','{textBox3.Text}','{trainingid.SelectedValue}','{pickupdate}','{village.SelectedValue}'";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(str, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                farmertainingid.Text = string.Empty;
                textBox3.Text = string.Empty;
                trainingid.SelectedIndex = -1;
                village.SelectedIndex = -1;
                LoadTrainingsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating training:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string delete = $"Exec farmertrainingdelete'{farmertainingid.Text}'";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(delete, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadTrainingsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting training:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string restore = $"Exec farmertrainingrestore'{farmertainingid.Text}'";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(restore, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadTrainingsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error restoring training:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void province_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (province.SelectedValue == null || province.SelectedValue is DataRowView)
                return;

            string str3 = $"SELECT IdDistrict, DistrictName FROM District WHERE IdProvince='{province.SelectedValue}' ORDER BY IdDistrict DESC";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(str3, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                district.DisplayMember = "DistrictName";
                district.ValueMember = "IdDistrict";
                district.DataSource = dt;
            }
        }

        private void district_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (district.SelectedValue == null || district.SelectedValue is DataRowView)
                return;

            string str4 = $"SELECT IdSector, SectorName FROM Sector WHERE IdDistrict='{district.SelectedValue}' ORDER BY IdSector DESC";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(str4, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                sector.DisplayMember = "SectorName";
                sector.ValueMember = "IdSector";
                sector.DataSource = dt;
            }
        }

        private void sector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sector.SelectedValue == null || sector.SelectedValue is DataRowView)
                return;

            string str5 = $"SELECT IdCell, CellName FROM Cell WHERE IdSector='{sector.SelectedValue}' ORDER BY IdCell DESC";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(str5, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                cell.DisplayMember = "CellName";
                cell.ValueMember = "IdCell";
                cell.DataSource = dt;
            }
        }

        private void cell_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cell.SelectedValue == null || cell.SelectedValue is DataRowView)
                return;

            string str6 = $"SELECT IdVillage, VillageName FROM Village WHERE IdCell='{cell.SelectedValue}' ORDER BY IdVillage DESC";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(str6, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                village.DisplayMember = "VillageName";
                village.ValueMember = "IdVillage";
                village.DataSource = dt;
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
            textBox3.Text = row.Cells["idfarmer"].Value?.ToString() ?? string.Empty;
            textBox2.Text = row.Cells["fullname"].Value?.ToString() ?? string.Empty;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadFarmersGrid(textBox1.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadFarmersGrid(textBox1.Text);
        }
    }
}