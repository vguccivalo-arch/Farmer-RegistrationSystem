using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace farmer__s_registration_system
{
    public partial class FarmerCrop : Form
    {
        static SqlConnection con = new SqlConnection(
            "Data Source=VALENTINO;Initial Catalog=farmerregistrationsystem;Integrated Security=True;Persist Security Info=True");

        public FarmerCrop()
        {
            InitializeComponent();
        }

        private void RefreshFarmerCropGrid()
        {
            string str = "SELECT * FROM ViewFarmerCrop ORDER BY IdFarmerCrop DESC";
            SqlDataAdapter da = new SqlDataAdapter(str, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "ViewFarmerCrop");
            dataGridView1.DataSource = new DataView(ds.Tables["ViewFarmerCrop"]);
        }

        private void RefreshFarmerGrid(string filterName = "")
        {
            string str9 = string.IsNullOrWhiteSpace(filterName)
                ? "SELECT * FROM ViewFarmer ORDER BY IdFarmer DESC"
                : "SELECT * FROM ViewFarmer WHERE FullName LIKE '%" + filterName.Replace("'", "''") + "%' ORDER BY IdFarmer DESC";

            SqlDataAdapter da9 = new SqlDataAdapter(str9, con);
            DataSet dps = new DataSet();
            da9.Fill(dps, "ViewFarmer");
            dataGridView2.DataSource = new DataView(dps.Tables["ViewFarmer"]);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            textBox2.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            textBox3.Text = row.Cells["IdFarmer"].Value?.ToString() ?? string.Empty;
            crop.SelectedValue = row.Cells["IdCrop"].Value;
            farmercropid.Text = row.Cells["IdFarmerCrop"].Value?.ToString() ?? string.Empty;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open) con.Close();
            con.Open();

            string strm = "EXEC farmercropprocedure '" + textBox3.Text.Replace("'", "''") + "','" + crop.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            farmercropid.Text = "";
            crop.SelectedIndex = -1;

            RefreshFarmerCropGrid();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open) con.Close();
            con.Open();

            string strm = "EXEC farmercropupdate '" + textBox2.Text.Replace("'", "''") + "','" + crop.SelectedValue + "','" + farmercropid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(strm, con);
            cmd.ExecuteNonQuery();

            RefreshFarmerCropGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open) con.Close();
            con.Open();

            string delete = "EXEC farmercropdelete '" + farmercropid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(delete, con);
            cmd.ExecuteNonQuery();

            RefreshFarmerCropGrid();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open) con.Close();
            con.Open();

            string restore = "EXEC farmercroprestore '" + farmercropid.Text.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(restore, con);
            cmd.ExecuteNonQuery();

            RefreshFarmerCropGrid();
        }

        private void FarmerCrop_Load(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Open) con.Close();
            con.Open();

            RefreshFarmerCropGrid();
            RefreshFarmerGrid();

            string str99 = "SELECT * FROM Crop ORDER BY IdCrop DESC";
            SqlDataAdapter da99 = new SqlDataAdapter(str99, con);
            DataSet dps9 = new DataSet();
            da99.Fill(dps9, "Crop");

            crop.DisplayMember = "CropName";
            crop.ValueMember = "IdCrop";
            crop.DataSource = new DataView(dps9.Tables["Crop"]);
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView2.Rows[e.RowIndex];
            textBox2.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            textBox3.Text = row.Cells["IdFarmer"].Value?.ToString() ?? string.Empty;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            RefreshFarmerGrid(textBox1.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            RefreshFarmerGrid(textBox1.Text);
        }
    }
}