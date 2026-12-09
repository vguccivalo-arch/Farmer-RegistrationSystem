using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace farmer__s_registration_system
{
    public partial class Settings : Form
    {
        private static readonly SqlConnection con = new SqlConnection(
            "Data Source=VALENTINO;Initial Catalog=farmerregistrationsystem;Integrated Security=True;Persist Security Info=True");

        public Settings()
        {
            InitializeComponent();
        }

        private void EnsureConnectionOpen()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            con.Open();
        }

        private void RefreshCropGrid()
        {
            string str0 = "SELECT * FROM Crop ORDER BY IdCrop DESC";
            SqlDataAdapter aa = new SqlDataAdapter(str0, con);
            DataSet ss = new DataSet();
            aa.Fill(ss, "Crop");
            dataGridView1.DataSource = new DataView(ss.Tables["Crop"]);
        }

        private void RefreshTrainingGrid()
        {
            string str0 = "SELECT * FROM Training ORDER BY IdTraining DESC";
            SqlDataAdapter aa = new SqlDataAdapter(str0, con);
            DataSet ss = new DataSet();
            aa.Fill(ss, "Training");
            dataGridView2.DataSource = new DataView(ss.Tables["Training"]);
        }

        private void RefreshActivityGrid()
        {
            string str0 = "SELECT * FROM activity ORDER BY idactivity DESC";
            SqlDataAdapter aa = new SqlDataAdapter(str0, con);
            DataSet ss = new DataSet();
            aa.Fill(ss, "activity");
            dataGridView3.DataSource = new DataView(ss.Tables["activity"]);
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            EnsureConnectionOpen();
            RefreshCropGrid();
            RefreshTrainingGrid();
            RefreshActivityGrid();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            cropid.Text = row.Cells["IdCrop"].Value?.ToString() ?? string.Empty;
            cropname.Text = row.Cells["CropName"].Value?.ToString() ?? string.Empty;
            croptype.SelectedItem = row.Cells["CropType"].Value?.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string strm = "EXEC cropprocedure '" + cropname.Text.Replace("'", "''") + "','" + (croptype.SelectedItem?.ToString() ?? string.Empty).Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            cropname.Text = "";
            croptype.SelectedIndex = -1;

            RefreshCropGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string strm = "EXEC cropupdate '" + cropid.Text.Replace("'", "''") + "','" + cropname.Text.Replace("'", "''") + "','" + (croptype.SelectedItem?.ToString() ?? string.Empty).Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            cropname.Text = "";
            croptype.SelectedIndex = -1;

            RefreshCropGrid();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string delete = "EXEC cropdelete '" + cropid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(delete, con);
            cmd.ExecuteNonQuery();

            RefreshCropGrid();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string restore = "EXEC croprestore '" + cropid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(restore, con);
            cmd.ExecuteNonQuery();

            RefreshCropGrid();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string strm = "EXEC trainingprocedure '" + trainingname.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            trainingname.Text = "";

            RefreshTrainingGrid();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string strm = "EXEC trainingupdate '" + trainingid.Text.Replace("'", "''") + "','" + trainingname.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            trainingname.Text = "";

            RefreshTrainingGrid();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string delete = "EXEC trainingdelete '" + trainingid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(delete, con);
            cmd.ExecuteNonQuery();

            RefreshTrainingGrid();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string restore = "EXEC trainingrestore '" + trainingid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(restore, con);
            cmd.ExecuteNonQuery();

            RefreshTrainingGrid();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView2.Rows[e.RowIndex];
            trainingname.Text = row.Cells["TrainingName"].Value?.ToString() ?? string.Empty;
            trainingid.Text = row.Cells["IdTraining"].Value?.ToString() ?? string.Empty;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string strm = "EXEC activityprocedure '" + activityname.Text.Replace("'", "''") + "','" + activitydescription.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            activityname.Text = activitydescription.Text = idactivity.Text = "";

            RefreshActivityGrid();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string strm = "EXEC activityupdate '" + activityname.Text.Replace("'", "''") + "','" + activitydescription.Text.Replace("'", "''") + "','" + idactivity.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            activityname.Text = activitydescription.Text = "";

            RefreshActivityGrid();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string delete = "EXEC activitydelete '" + idactivity.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(delete, con);
            cmd.ExecuteNonQuery();

            RefreshActivityGrid();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string restore = "EXEC activityrestore '" + idactivity.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(restore, con);
            cmd.ExecuteNonQuery();

            RefreshActivityGrid();
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView3.Rows[e.RowIndex];
            activityname.Text = row.Cells["activityname"].Value?.ToString() ?? string.Empty;
            activitydescription.Text = row.Cells["activitydescription"].Value?.ToString() ?? string.Empty;
            idactivity.Text = row.Cells["idactivity"].Value?.ToString() ?? string.Empty;
        }
    }
}