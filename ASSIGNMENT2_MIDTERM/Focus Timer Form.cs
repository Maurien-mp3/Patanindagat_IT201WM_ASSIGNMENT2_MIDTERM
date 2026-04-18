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
    public partial class Focus_Timer_Form : Form
    {
        public Focus_Timer_Form()
        {
            InitializeComponent();
        }

        private int totalSeconds;

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    MessageBox.Show("Please enter minutes.", "Input Error");
                    return;
                }

                int minutes = int.Parse(txtMinutes.Text);

                if (minutes <= 0)
                {
                    MessageBox.Show("Please enter a number greater than 0.", "Input Error");
                    return;
                }

                totalSeconds = minutes * 60;
                timer1.Enabled = true;
                btnStart.Enabled = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Numeric validation failed: Please enter numbers only.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            btnStart.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                totalSeconds--;
                int mins = totalSeconds / 60;
                int secs = totalSeconds % 60;
                lblCountdown.Text = string.Format("{0:00}:{1:00}", mins, secs);
            }
            else
            {
                timer1.Enabled = false;
                btnStart.Enabled = true;
                MessageBox.Show("Focus session complete!", "Timer");
            }
        }
    }
}

