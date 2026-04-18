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
    public partial class Daily_Planner_Form : Form
    {
        public Daily_Planner_Form()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lstTasks.Items.Clear();
                txtTaskName.Clear();
                cmbPriority.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing tasks: " + ex.Message, "Error");
            }
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTaskName.Text))
                {
                    MessageBox.Show("Task Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbPriority.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Priority level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string taskEntry = $"{cmbPriority.SelectedItem} | {txtTaskName.Text}";
                lstTasks.Items.Add(taskEntry);

                txtTaskName.Clear();
                cmbPriority.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
    }
}
