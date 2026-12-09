using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace farmer__s_registration_system
{
    public partial class Reportfiltered : Form
    {
        static SqlConnection con = new SqlConnection(
            "Data Source=VALENTINO;Initial Catalog=farmerregistrationsystem;Integrated Security=True;Persist Security Info=True");

        private bool _isLoading = false;

        public Reportfiltered()
        {
            InitializeComponent();
        }

        private void EnsureConnectionOpen()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
            con.Open();
        }

        private void BindGrid(DataGridView grid, string sql, string tableName)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataSet ds = new DataSet();
            da.Fill(ds, tableName);
            grid.DataSource = new DataView(ds.Tables[tableName]);
        }

        private void FRfiltered_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            try
            {
                EnsureConnectionOpen();

                string str1 = "SELECT * FROM Province ORDER BY IdProvince DESC";
                SqlDataAdapter sa = new SqlDataAdapter(str1, con);
                DataSet dds = new DataSet();
                sa.Fill(dds, "Province");
                province.DisplayMember = "ProvinceName";
                province.ValueMember = "IdProvince";
                province.DataSource = new DataView(dds.Tables["Province"]);
                province.SelectedIndex = -1;

                string str11 = "SELECT * FROM Province ORDER BY IdProvince DESC";
                SqlDataAdapter sa1 = new SqlDataAdapter(str11, con);
                DataSet dds1 = new DataSet();
                sa1.Fill(dds1, "Province");
                comboBox5.DisplayMember = "ProvinceName";
                comboBox5.ValueMember = "IdProvince";
                comboBox5.DataSource = new DataView(dds1.Tables["Province"]);
                comboBox5.SelectedIndex = -1;

                string str112 = "SELECT * FROM Province ORDER BY IdProvince DESC";
                SqlDataAdapter sa12 = new SqlDataAdapter(str112, con);
                DataSet dds12 = new DataSet();
                sa12.Fill(dds12, "Province");
                comboBox10.DisplayMember = "ProvinceName";
                comboBox10.ValueMember = "IdProvince";
                comboBox10.DataSource = new DataView(dds12.Tables["Province"]);
                comboBox10.SelectedIndex = -1;

                string str10 = "SELECT * FROM activity ORDER BY idactivity DESC";
                SqlDataAdapter sap = new SqlDataAdapter(str10, con);
                DataSet ddsz = new DataSet();
                sap.Fill(ddsz, "activity");
                activityid.DisplayMember = "activityname";
                activityid.ValueMember = "idactivity";
                activityid.DataSource = new DataView(ddsz.Tables["activity"]);
                activityid.SelectedIndex = -1;

                string str99 = "SELECT * FROM Training ORDER BY IdTraining DESC";
                SqlDataAdapter da99 = new SqlDataAdapter(str99, con);
                DataSet dps9 = new DataSet();
                da99.Fill(dps9, "Training");
                comboBox12.DisplayMember = "TrainingName";
                comboBox12.ValueMember = "IdTraining";
                comboBox12.DataSource = new DataView(dps9.Tables["Training"]);
                comboBox12.SelectedIndex = -1;

                string str991 = "SELECT * FROM Crop ORDER BY IdCrop DESC";
                SqlDataAdapter da991 = new SqlDataAdapter(str991, con);
                DataSet dps91 = new DataSet();
                da991.Fill(dps91, "Crop");
                crop.DisplayMember = "CropName";
                crop.ValueMember = "IdCrop";
                crop.DataSource = new DataView(dps91.Tables["Crop"]);
                crop.SelectedIndex = -1;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void province_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void district_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void sector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || sector.SelectedValue == null || sector.SelectedValue is DataRowView)
                return;

            string str5 = "SELECT * FROM Cell WHERE IdSector = '" + sector.SelectedValue + "'";
            SqlDataAdapter se = new SqlDataAdapter(str5, con);
            DataSet ds3 = new DataSet();
            se.Fill(ds3, "Cell");
            cell.DisplayMember = "CellName";
            cell.ValueMember = "IdCell";
            cell.DataSource = new DataView(ds3.Tables["Cell"]);

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE IdSector = '" + sector.SelectedValue + "'", "Viewfarmer");
        }

        private void cell_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cell.SelectedValue == null || cell.SelectedValue is DataRowView)
                return;

            string str6 = "SELECT * FROM Village WHERE IdCell = '" + cell.SelectedValue + "' ORDER BY IdVillage DESC";
            SqlDataAdapter sf = new SqlDataAdapter(str6, con);
            DataSet ds4 = new DataSet();
            sf.Fill(ds4, "Village");
            village.DisplayMember = "VillageName";
            village.ValueMember = "IdVillage";
            village.DataSource = new DataView(ds4.Tables["Village"]);

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE IdCell = '" + cell.SelectedValue + "'", "Viewfarmer");
        }

        private void village_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void sex_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void button5_Click(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void button6_Click(object sender, EventArgs e)
        {
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void province_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_isLoading || province.SelectedValue == null || province.SelectedValue is DataRowView)
                return;

            string str3 = "SELECT * FROM District WHERE IdProvince = '" + province.SelectedValue + "'";
            SqlDataAdapter sc = new SqlDataAdapter(str3, con);
            DataSet ds1 = new DataSet();
            sc.Fill(ds1, "District");
            district.DisplayMember = "DistrictName";
            district.ValueMember = "IdDistrict";
            district.DataSource = new DataView(ds1.Tables["District"]);

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE IdProvince = '" + province.SelectedValue + "'", "Viewfarmer");
        }

        private void district_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_isLoading || district.SelectedValue == null || district.SelectedValue is DataRowView)
                return;

            string str4 = "SELECT * FROM Sector WHERE IdDistrict = '" + district.SelectedValue + "'";
            SqlDataAdapter sd = new SqlDataAdapter(str4, con);
            DataSet ds2 = new DataSet();
            sd.Fill(ds2, "Sector");
            sector.DisplayMember = "SectorName";
            sector.ValueMember = "IdSector";
            sector.DataSource = new DataView(ds2.Tables["Sector"]);

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE IdDistrict = '" + district.SelectedValue + "'", "Viewfarmer");
        }

        private void sector_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_isLoading || sector.SelectedValue == null || sector.SelectedValue is DataRowView)
                return;

            string str5 = "SELECT * FROM Cell WHERE IdSector = '" + sector.SelectedValue + "'";
            SqlDataAdapter se = new SqlDataAdapter(str5, con);
            DataSet ds3 = new DataSet();
            se.Fill(ds3, "Cell");
            cell.DisplayMember = "CellName";
            cell.ValueMember = "IdCell";
            cell.DataSource = new DataView(ds3.Tables["Cell"]);

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE IdSector = '" + sector.SelectedValue + "'", "Viewfarmer");
        }

        private void cell_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_isLoading || cell.SelectedValue == null || cell.SelectedValue is DataRowView)
                return;

            string str6 = "SELECT * FROM Village WHERE IdCell = '" + cell.SelectedValue + "' ORDER BY IdVillage DESC";
            SqlDataAdapter sf = new SqlDataAdapter(str6, con);
            DataSet ds4 = new DataSet();
            sf.Fill(ds4, "Village");
            village.DisplayMember = "VillageName";
            village.ValueMember = "IdVillage";
            village.DataSource = new DataView(ds4.Tables["Village"]);

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE IdCell = '" + cell.SelectedValue + "'", "Viewfarmer");
        }

        private void village_SelectedIndexChanged_1(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FR AS SELECT IdFarmer, FullName, Sex, DOB, Phone, ProvinceName, DistrictName, SectorName, CellName, VillageName, FarmerStatus FROM dbo.Viewfarmer WHERE IdProvince = '" + province.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            Farmerfiltered FFR = new Farmerfiltered();
            FFR.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FR AS SELECT IdFarmer, FullName, Sex, DOB, Phone, ProvinceName, DistrictName, SectorName, CellName, VillageName, FarmerStatus, IdProvince, IdDistrict, IdSector, IdCell, IdVillage FROM dbo.Viewfarmer WHERE IdDistrict = '" + district.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            Farmerfiltered FFR = new Farmerfiltered();
            FFR.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FR AS SELECT IdFarmer, FullName, Sex, DOB, Phone, ProvinceName, DistrictName, SectorName, CellName, VillageName, FarmerStatus FROM dbo.Viewfarmer WHERE IdSector = '" + sector.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            Farmerfiltered FFR = new Farmerfiltered();
            FFR.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FR AS SELECT IdFarmer, FullName, Sex, DOB, Phone, ProvinceName, DistrictName, SectorName, CellName, VillageName, FarmerStatus FROM dbo.Viewfarmer WHERE IdCell = '" + cell.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            Farmerfiltered FFR = new Farmerfiltered();
            FFR.Show();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FR AS SELECT IdFarmer, FullName, Sex, DOB, Phone, ProvinceName, DistrictName, SectorName, CellName, VillageName, FarmerStatus FROM dbo.Viewfarmer WHERE IdVillage = '" + village.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            Farmerfiltered FFR = new Farmerfiltered();
            FFR.Show();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FR AS SELECT IdFarmer, FullName, Sex, DOB, Phone, ProvinceName, DistrictName, SectorName, CellName, VillageName, FarmerStatus FROM dbo.Viewfarmer WHERE Sex = '" + (sex.SelectedItem?.ToString() ?? string.Empty) + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            Farmerfiltered FFR = new Farmerfiltered();
            FFR.Show();
        }

        private void sex_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_isLoading || sex.SelectedItem == null)
                return;

            BindGrid(dataGridView1, "SELECT * FROM Viewfarmer WHERE Sex = '" + sex.SelectedItem + "'", "Viewfarmer");
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || comboBox5.SelectedValue == null || comboBox5.SelectedValue is DataRowView)
                return;

            string str3 = "SELECT * FROM District WHERE IdProvince = '" + comboBox5.SelectedValue + "'";
            SqlDataAdapter sc = new SqlDataAdapter(str3, con);
            DataSet ds1 = new DataSet();
            sc.Fill(ds1, "District");
            comboBox1.DisplayMember = "DistrictName";
            comboBox1.ValueMember = "IdDistrict";
            comboBox1.DataSource = new DataView(ds1.Tables["District"]);

            BindGrid(dataGridView2, "SELECT * FROM Viewfarmer WHERE IdProvince = '" + comboBox5.SelectedValue + "'", "Viewfarmer");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || comboBox1.SelectedValue == null || comboBox1.SelectedValue is DataRowView)
                return;

            string str4 = "SELECT * FROM Sector WHERE IdDistrict = '" + comboBox1.SelectedValue + "'";
            SqlDataAdapter sd = new SqlDataAdapter(str4, con);
            DataSet ds2 = new DataSet();
            sd.Fill(ds2, "Sector");
            comboBox3.DisplayMember = "SectorName";
            comboBox3.ValueMember = "IdSector";
            comboBox3.DataSource = new DataView(ds2.Tables["Sector"]);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || comboBox3.SelectedValue == null || comboBox3.SelectedValue is DataRowView)
                return;

            string str5 = "SELECT * FROM Cell WHERE IdSector = '" + comboBox3.SelectedValue + "'";
            SqlDataAdapter se = new SqlDataAdapter(str5, con);
            DataSet ds3 = new DataSet();
            se.Fill(ds3, "Cell");
            cell1.DisplayMember = "CellName";
            cell1.ValueMember = "IdCell";
            cell1.DataSource = new DataView(ds3.Tables["Cell"]);

            BindGrid(dataGridView2, "SELECT * FROM Viewfarmer WHERE IdSector = '" + comboBox3.SelectedValue + "'", "Viewfarmer");
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cell1.SelectedValue == null || cell1.SelectedValue is DataRowView)
                return;

            string str6 = "SELECT * FROM Village WHERE IdCell = '" + cell1.SelectedValue + "' ORDER BY IdVillage DESC";
            SqlDataAdapter sf = new SqlDataAdapter(str6, con);
            DataSet ds4 = new DataSet();
            sf.Fill(ds4, "Village");
            comboBox2.DisplayMember = "VillageName";
            comboBox2.ValueMember = "IdVillage";
            comboBox2.DataSource = new DataView(ds4.Tables["Village"]);
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || comboBox6.SelectedItem == null)
                return;

            BindGrid(dataGridView1, "SELECT * FROM ViewFarmerActivity WHERE Sex = '" + comboBox6.SelectedItem + "'", "ViewFarmerActivity");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FAview AS SELECT IdFarmerActivity, FullName, Sex, DOB, Phone, ActivityDate, ActivityName, ProvinceName, DistrictName, SectorName, CellName, VillageName FROM dbo.ViewFarmerActivity WHERE IdProvince = '" + comboBox5.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            FarmerActiviytyfiltered FFR = new FarmerActiviytyfiltered();
            FFR.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FAview AS SELECT IdFarmerActivity, FullName, Sex, DOB, Phone, ActivityDate, ActivityName, ProvinceName, DistrictName, SectorName, CellName, VillageName FROM dbo.ViewFarmerActivity WHERE IdDistrict = '" + comboBox1.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            FarmerActiviytyfiltered FFR = new FarmerActiviytyfiltered();
            FFR.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FAview AS SELECT IdFarmerActivity, FullName, Sex, DOB, Phone, ActivityDate, ActivityName, ProvinceName, DistrictName, SectorName, CellName, VillageName FROM dbo.ViewFarmerActivity WHERE IdSector = '" + comboBox3.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            FarmerActiviytyfiltered FFR = new FarmerActiviytyfiltered();
            FFR.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FAview AS SELECT IdFarmerActivity, FullName, Sex, DOB, Phone, ActivityDate, ActivityName, ProvinceName, DistrictName, SectorName, CellName, VillageName FROM dbo.ViewFarmerActivity WHERE IdCell = '" + cell1.SelectedValue + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            FarmerActiviytyfiltered FFR = new FarmerActiviytyfiltered();
            FFR.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string str2 = "ALTER VIEW FAview AS SELECT IdFarmerActivity, FullName, Sex, DOB, Phone, ActivityDate, ActivityName, ProvinceName, DistrictName, SectorName, CellName, VillageName FROM dbo.ViewFarmerActivity WHERE Sex = '" + (comboBox6.SelectedItem?.ToString() ?? string.Empty) + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            FarmerActiviytyfiltered FFR = new FarmerActiviytyfiltered();
            FFR.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            EnsureConnectionOpen();

            string pickupdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string pickupdate1 = datepicker2.Value.ToString("yyyy-MM-dd");

            string str2 = "ALTER VIEW FAview AS SELECT IdFarmerActivity, FullName, Sex, DOB, Phone, ActivityDate, ActivityName, ProvinceName, DistrictName, SectorName, CellName, VillageName FROM dbo.ViewFarmerActivity WHERE ActivityDate >= '" + pickupdate + "' AND ActivityDate <= '" + pickupdate1 + "'";
            SqlCommand cmd = new SqlCommand(str2, con);
            cmd.ExecuteNonQuery();

            FarmerActiviytyfiltered FFR = new FarmerActiviytyfiltered();
            FFR.Show();
        }

        private void activityid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || activityid.SelectedValue == null || activityid.SelectedValue is DataRowView)
                return;

            BindGrid(dataGridView1, "SELECT * FROM ViewFarmerActivity WHERE IdActivity = '" + activityid.SelectedValue + "'", "ViewFarmerActivity");
        }

        // Stub handlers matching Reportfiltered.Designer.cs event wires
        private void tabPage3_Click(object sender, EventArgs e) { }
        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button20_Click(object sender, EventArgs e) { }
        private void button10_Click(object sender, EventArgs e) { }
        private void button14_Click(object sender, EventArgs e) { }
        private void button15_Click(object sender, EventArgs e) { }
        private void button16_Click(object sender, EventArgs e) { }
        private void button17_Click(object sender, EventArgs e) { }
        private void button18_Click(object sender, EventArgs e) { }
        private void comboBox11_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox12_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox4_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox10_SelectedIndexChanged(object sender, EventArgs e) { }
        private void button21_Click(object sender, EventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label15_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void datepicker2_ValueChanged(object sender, EventArgs e) { }
        private void groupBox4_Enter(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void groupBox1_Enter_1(object sender, EventArgs e) { }
        private void groupBox2_Enter_1(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void FarmerReport_SelectedIndexChanged(object sender, EventArgs e) { }
        private void button19_Click(object sender, EventArgs e) { }
        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void crop_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
