using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASSIGNMENT2_MIDTERM
{
    public partial class About_Form : Form
    {
        public About_Form()
        {
            InitializeComponent();
            lblSystemDescription.Text = "Productivity & Habit Tracker MDI System";
            lblDeveloper.Text = "Developer: [Your Name]";
            lblVersion.Text = "Version: 1.0.0";
        }

        private void lblDeveloper_TextChanged(object sender, EventArgs e)
        {

        }

        private void About_Form_Load(object sender, EventArgs e)
        {

        }
    }

}
