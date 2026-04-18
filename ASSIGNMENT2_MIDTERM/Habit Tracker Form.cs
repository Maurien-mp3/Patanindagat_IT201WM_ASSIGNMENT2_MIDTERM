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
    public partial class Habit_Tracker_Form : Form
    {
        public Habit_Tracker_Form()
        {
            InitializeComponent();
        }

        private void btnMarkAsDone_Click(object sender, EventArgs e)
        {
            if (lstHabits.SelectedIndex != -1)
            {
                string currentItem = lstHabits.SelectedItem.ToString();
                if (!currentItem.Contains("(Done)"))
                {
                    lstHabits.Items[lstHabits.SelectedIndex] = currentItem + " (Done)";
                }
            }
            else
            {
                MessageBox.Show("Please select a habit from the list first.", "Selection Required");
            }
        }

        private void btnAddHabit_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHabitName.Text))
            {
                MessageBox.Show("Please enter a habit name.", "Validation Error");
                return;
            }
            lstHabits.Items.Add(txtHabitName.Text);
            txtHabitName.Clear();
        }
    }
}
