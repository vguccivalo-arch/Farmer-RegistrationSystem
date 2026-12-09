using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace farmer__s_registration_system
{
    public partial class menuform : Form
    {
        public menuform()
        {
            InitializeComponent();
        }

        private void farmerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            farmer str = new farmer();
            str.Show();
        }

        private void cropToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void activityToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void trainingToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void farmeractivityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            farmer_s_activities str = new farmer_s_activities();
            str.Show();
        }

        private void farmertrainingToolStripMenuItem_Click(object sender, EventArgs e)
        {
           farmer_s_training str = new farmer_s_training();
            str.Show();
        }

        private void farmercopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FarmerCrop str = new FarmerCrop();
            str.Show();

        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reportfiltered str = new Reportfiltered();
            str.Show();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Settings str = new Settings();
            str.Show();
        }
    }
}
