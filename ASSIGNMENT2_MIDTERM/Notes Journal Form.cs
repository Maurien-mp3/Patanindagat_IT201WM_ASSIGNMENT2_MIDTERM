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
    public partial class Notes_Journal_Form : Form
    {
        public Notes_Journal_Form()
        {
            InitializeComponent();
        }

        private void btnSaveNote_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoteContent.Text))
            {
                MessageBox.Show("Note is empty. Nothing to save.", "Validation Error");
            }
            else
            {
                MessageBox.Show("Note saved successfully!", "Journal");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNoteContent.Clear();
        }
    }
}
    

