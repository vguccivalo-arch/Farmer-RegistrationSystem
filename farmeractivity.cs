using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace farmer__s_registration_system
{
    public partial class farmer_s_activities : Form
    {
        static SqlConnection con = new SqlConnection("Data Source=VALENTINO;Initial Catalog=farmerregistrationsystem;Integrated Security=True;Persist security Info=true");
        public farmer_s_activities()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["idfarmer"].Value.ToString();
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["fullname"].Value.ToString();
            activityid.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["idactivity"].Value.ToString();
            farmeractivityid.Text = dataGridView1.Rows[e.RowIndex].Cells["IDfarmeractivity"].Value.ToString();
            date.Text = dataGridView1.Rows[e.RowIndex].Cells["activitydate"].Value.ToString();
            province.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdProvince"].Value.ToString();
            district.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdDistrict"].Value.ToString();

            sector.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdSector"].Value.ToString();
            cell.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdCell"].Value.ToString();
            village.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdVillage"].Value.ToString();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void farmer_s_activities_Load(object sender, EventArgs e)
        {
            con.Close();
            con.Open();

            string str = "select* from ViewFarmeractivity order by IDfarmeractivity desc";

            SqlDataAdapter da = new SqlDataAdapter(str, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "ViewFarmeractivity");
            DataView dv = new DataView(ds.Tables["ViewFarmeractivity"]);
            dataGridView1.DataSource = dv;

            string str9 = "select* from ViewFarmer order by idfarmer desc";

            SqlDataAdapter da9 = new SqlDataAdapter(str9, con);
            DataSet dps = new DataSet();
            da9.Fill(dps, "ViewFarmer");
            DataView dvp = new DataView(dps.Tables["ViewFarmer"]);
            dataGridView2.DataSource = dvp;
             
            string str1 = "select* from Province order by ProvinceName desc";

            SqlDataAdapter sa = new SqlDataAdapter(str1, con);
            DataSet dds = new DataSet();
            sa.Fill(dds, "Province");
            DataView dv1 = new DataView(dds.Tables["Province"]);
            
            province.DisplayMember = "ProvinceName";
            province.ValueMember = "IdProvince";
            province.DataSource = dv1;



            string str10 = "select* from activity order by idactivity desc";

            SqlDataAdapter sap = new SqlDataAdapter(str10, con);
            DataSet ddsz = new DataSet();
            sap.Fill(ddsz, "activity");
            DataView dv17 = new DataView(ddsz.Tables["activity"]);

            activityid.DisplayMember = "activityname";
            activityid.ValueMember = "idactivity";
            activityid.DataSource = dv17;








        }

        private void Save_Click(object sender, EventArgs e)
        {



            con.Close();
            con.Open();

            string pickupdate = date.Value.Month.ToString() + "/" + date.Value.Day.ToString() + "/" + date.Value.Year.ToString();

            string str = "Exec farmeractivityprocedure'" + textBox3.Text + "','" + activityid.SelectedValue + "','" + pickupdate+"','" + village.SelectedValue + "'";
            SqlCommand Cmd = new SqlCommand(str, con);
            Cmd.ExecuteNonQuery();



            textBox2.Text = "";
              activityid.SelectedValue = village.SelectedValue = "0";
            string str9 = "select* from ViewFarmeractivity order by IDfarmeractivity desc";

            SqlDataAdapter da = new SqlDataAdapter(str9, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "ViewFarmeractivity");
            DataView dv = new DataView(ds.Tables["ViewFarmeractivity"]);
            dataGridView1.DataSource = dv;

        }

        private void button2_Click(object sender, EventArgs e)
        {



            con.Close();
            con.Open();
            string pickupdate = date.Value.Month.ToString() + "/" + date.Value.Day.ToString() + "/" + date.Value.Year.ToString();

            //string str = "Exec farmeractivityupdate'" + farmeractivityid.Text+"','"+ textBox3.Text + "''" + activityid.SelectedValue + "','" + pickupdate+"','"+ village.SelectedValue +"'";
            //SqlCommand Cmd = new SqlCommand(str, con);
            //Cmd.ExecuteNonQuery();
            string stri = " EXEC farmeractivityupdate '" + farmeractivityid.Text + "', '" + textBox3.Text + "', '" + activityid.SelectedValue + "', '" + pickupdate + "', '" + village.SelectedValue + "'  ";
            SqlCommand cfd = new SqlCommand(stri, con);
            cfd.ExecuteNonQuery();



            string str9 = "select* from ViewFarmeractivity order by IDfarmeractivity desc";

            SqlDataAdapter da = new SqlDataAdapter(str9, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "ViewFarmeractivity");
            DataView dv = new DataView(ds.Tables["ViewFarmeractivity"]);
            dataGridView1.DataSource = dv;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            con.Close();
            con.Open();
            string delete = "Exec farmeractivitydelete'" + farmeractivityid.Text + "'";
            SqlCommand cmd = new SqlCommand(delete, con);
            cmd.ExecuteNonQuery();
            string str1 = "select* from ViewFarmeractivity order by  IDfarmeractivity  desc";

            SqlDataAdapter da = new SqlDataAdapter(str1, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "ViewFarmeractivity");
            DataView dv = new DataView(ds.Tables["ViewFarmeractivity"]);
            dataGridView1.DataSource = dv;
        }

        private void button4_Click(object sender, EventArgs e)
        {

            con.Close();
            con.Open();


            string restore = "Exec farmeeractivityrestore'" + farmeractivityid.Text + "'";
            SqlCommand cmd = new SqlCommand(restore, con);
            cmd.ExecuteNonQuery();




            string str1 = "select* from ViewFarmeractivity order by  IDfarmeractivity desc";

            SqlDataAdapter da = new SqlDataAdapter(str1, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "ViewFarmeractivity");
            DataView dv = new DataView(ds.Tables["ViewFarmeractivity"]);
            dataGridView1.DataSource = dv;
        }

        private void province_TextChanged(object sender, EventArgs e)
        {

        }

        private void province_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str3 = "select* from District where IdProvince='" + province.SelectedValue + "'";

            SqlDataAdapter sc = new SqlDataAdapter(str3, con);
            DataSet ds1 = new DataSet();
            sc.Fill(ds1, "District");
            DataView dv3 = new DataView(ds1.Tables["District"]);
           
            district.DisplayMember = "DistrictName";
            district.ValueMember = "IdDistrict";
            district.DataSource = dv3;
        }

        private void district_SelectedIndexChanged(object sender, EventArgs e)
        {

            string str4 = "select* from Sector where IdDistrict = '"+ district.SelectedValue + "' ";

            SqlDataAdapter sd = new SqlDataAdapter(str4, con);
            DataSet ds2 = new DataSet();
            sd.Fill(ds2, "Sector");
            DataView dv4 = new DataView(ds2.Tables["Sector"]);
            
            sector.DisplayMember = "SectorName";
            sector.ValueMember = "IdSector";
            sector.DataSource = dv4;

        }

        private void sector_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str5 = "select* from Cell  where IdSector='" + sector.SelectedValue + "'";

            SqlDataAdapter se = new SqlDataAdapter(str5, con);
            DataSet ds3 = new DataSet();
            se.Fill(ds3, "Cell");
            DataView dv5 = new DataView(ds3.Tables["Cell"]);
            
            cell.DisplayMember = "CellName";
            cell.ValueMember = "IdCell";
            cell.DataSource = dv5;
        }

        private void cell_SelectedIndexChanged(object sender, EventArgs e)
        {

            string str6 = "select* from Village  where IdCell ='" + cell.SelectedValue + "'";

            SqlDataAdapter sf = new SqlDataAdapter(str6, con);
            DataSet ds4 = new DataSet();
            sf.Fill(ds4, "Village");
            DataView vv6 = new DataView(ds4.Tables["Village"]);
            
            village.DisplayMember = "VillageName";
            village.ValueMember = "IdVillage";
            village.DataSource = vv6;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox3.Text = dataGridView2.Rows[e.RowIndex].Cells["idfarmer"].Value.ToString();

            textBox2.Text = dataGridView2.Rows[e.RowIndex].Cells["fullname"].Value.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            string str55 = "select* from Viewfarmer where fullname like'%" + textBox1.Text+"%' order by  idfarmer desc";

            SqlDataAdapter da5 = new SqlDataAdapter(str55, con);
            DataSet ds5 = new DataSet();
            da5.Fill(ds5, "Viewfarmer");
            DataView dv5 = new DataView(ds5.Tables["Viewfarmer"]);
            dataGridView2.DataSource = dv5;
        }

        private void activityid_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str55 = "select* from Viewfarmer where fullname like'%" + textBox1.Text + "%' order by  idfarmer desc";

            SqlDataAdapter da5 = new SqlDataAdapter(str55, con);
            DataSet ds5 = new DataSet();
            da5.Fill(ds5, "Viewfarmer");
            DataView dv5 = new DataView(ds5.Tables["Viewfarmer"]);
            dataGridView2.DataSource = dv5;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
