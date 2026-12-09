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
    public partial class farmer : Form
    {

        static SqlConnection con = new SqlConnection("Data Source=VALENTINO;Initial Catalog=farmerregistrationsystem;Integrated Security=True;Persist security Info=true");
    
        public farmer()
        {
            InitializeComponent();
        }

        private void farmer_Load(object sender, EventArgs e)
        {
            con.Close();
            con.Open();

            string str = "select* from Viewfarmer order by idfarmer desc";

            SqlDataAdapter da = new SqlDataAdapter(str, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Viewfarmer");
            DataView dv = new DataView(ds.Tables["Viewfarmer"]);
            dataGridView1.DataSource = dv;


            string str1 = "select* from Province order by IdProvince desc";

            SqlDataAdapter sa = new SqlDataAdapter(str1, con);
            DataSet dds= new DataSet();
            sa.Fill(dds, "Province");
            DataView dv1 = new DataView(dds.Tables["Province"]);
            province.DisplayMember = "ProvinceName";
            province.ValueMember = "IdProvince";
            province.SelectedValue = "0";
            province.DataSource = dv1;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Close();
            con.Open();

            string pickupdate = dob.Value.Month.ToString() + "/" + dob.Value.Day.ToString() + "/" + dob.Value.Year.ToString();

            string str = "Exec farmerprocedure'"  + firstname.Text+"','"+ lastname.Text + "','"+ sex.SelectedItem+"','"+ pickupdate + "','"+ village.SelectedValue+"','"+ phone.Text+"','"+ email.Text+"'";           
            SqlCommand Cmd = new SqlCommand(str, con);
            Cmd.ExecuteNonQuery();



            firstname.Text=lastname.Text = phone.Text= email.Text= "";
            sex.SelectedItem = province.SelectedValue = district.SelectedValue = sector.SelectedValue = cell.SelectedValue = village.SelectedValue = "0";
            
            string str0 = "select* from Viewfarmer order by idfarmer desc ";
            SqlDataAdapter aa = new SqlDataAdapter(str0, con);
            DataSet ss = new DataSet();
            aa.Fill(ss, "Viewfarmer");
            DataView ddv = new DataView(ss.Tables["Viewfarmer"]);
            dataGridView1.DataSource = ddv;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            idfarmer.Text = dataGridView1.Rows[e.RowIndex].Cells["idfarmer"].Value.ToString();
            firstname.Text = dataGridView1.Rows[e.RowIndex].Cells["firstname"].Value.ToString();
            lastname.Text = dataGridView1.Rows[e.RowIndex].Cells["lastname"].Value.ToString();
            sex.SelectedItem = dataGridView1.Rows[e.RowIndex].Cells["sex"].Value.ToString();
            dob.Text = dataGridView1.Rows[e.RowIndex].Cells["dob"].Value.ToString();
            province.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdProvince"].Value.ToString();
            district.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdDistrict"].Value.ToString();
            sector.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdSector"].Value.ToString();
            cell.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdCell"].Value.ToString();
            village.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["IdVillage"].Value.ToString();
            phone.Text = dataGridView1.Rows[e.RowIndex].Cells["phone"].Value.ToString();
            email.Text = dataGridView1.Rows[e.RowIndex].Cells["email"].Value.ToString();
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Close();
            con.Open();

            string pickupdate = dob.Value.Month.ToString() + "/" + dob.Value.Day.ToString() + "/" + dob.Value.Year.ToString();

            string str = "Exec farmerupdate'" + idfarmer.Text+"','" + firstname.Text+ "','" +lastname.Text + "','" + sex.SelectedItem + "','" + pickupdate + "','" + village.SelectedValue + "','" + phone.Text + "','" + email.Text + "'";
            SqlCommand Cmd = new SqlCommand(str, con);
            Cmd.ExecuteNonQuery();



            firstname.Text=lastname.Text = phone.Text = email.Text = "";
            sex.SelectedItem  = village.SelectedValue = "0";
            
            string str0 = "select* from Viewfarmer order by idfarmer desc ";
            SqlDataAdapter aa = new SqlDataAdapter(str0, con);
            DataSet ss = new DataSet();
            aa.Fill(ss, "Viewfarmer");
            DataView ddv = new DataView(ss.Tables["Viewfarmer"]);
            dataGridView1.DataSource = ddv;

        }

        private void button3_Click(object sender, EventArgs e)
        {

            con.Close();
            con.Open();
            string delete = "EXEC farmerdelete'" + idfarmer.Text + "'";
            SqlCommand cmd = new SqlCommand(delete, con);
            cmd.ExecuteNonQuery();
            
            string str1 = "select* from Viewfarmer order by idfarmer desc";
            SqlDataAdapter da = new SqlDataAdapter(str1, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Viewfarmer");
            DataView dv = new DataView(ds.Tables["Viewfarmer"]);
            dataGridView1.DataSource = dv;
        }

        private void button4_Click(object sender, EventArgs e)
        {

            con.Close();
            con.Open();

            
            string restore = " EXEC farmerrestore '" + idfarmer.Text + "'";
            SqlCommand cmd = new SqlCommand(restore, con);
            cmd.ExecuteNonQuery();




            string str1 = "select* from Viewfarmer order by idfarmer desc";
            SqlDataAdapter da = new SqlDataAdapter(str1, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Viewfarmer");
            DataView dv = new DataView(ds.Tables["Viewfarmer"]);
            dataGridView1.DataSource = dv;
        }

        private void province_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str3 = "select* from District   where IdProvince='"+ province.SelectedValue + "' order by IdDistrict desc";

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
            string str4 = "select* from Sector  where IdDistrict='"+district.SelectedValue+"' order by IdSector desc";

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
            string str5 = "select* from Cell  where IdSector='"+sector.SelectedValue +"'order  by IdCell desc";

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
            string str6 = "select * from Village  where IdCell ='"+cell.SelectedValue+"' order by IdVillage desc";

            SqlDataAdapter sf = new SqlDataAdapter(str6, con);
            DataSet ds4 = new DataSet();
            sf.Fill(ds4, "Village");
            DataView vv6 = new DataView(ds4.Tables["Village"]);
            village.DisplayMember = "VillageName";
            village.ValueMember = "IdVillage";
            village.DataSource = vv6;

        }

        private void village_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dob_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
