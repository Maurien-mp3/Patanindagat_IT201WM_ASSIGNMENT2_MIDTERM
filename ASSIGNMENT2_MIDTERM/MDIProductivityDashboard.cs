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
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void buttonToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Daily_Planner_Form form3 = new Daily_Planner_Form();
            form3.MdiParent = this;
            form3.Show();
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Notes_Journal_Form form4 = new Notes_Journal_Form();
            form4.MdiParent = this;
            form4.Show();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Habit_Tracker_Form form5 = new Habit_Tracker_Form();
            form5.MdiParent = this;
            form5.Show();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Focus_Timer_Form form6 = new Focus_Timer_Form();
            form6.MdiParent = this;
            form6.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About_Form form7 = new About_Form();
            form7.MdiParent = this;
            form7.Show();
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowChildForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate();
                    return;
                }
            }
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);
        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileVertical);

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ShowChildForm(new Daily_Planner_Form());
        }

    }
}