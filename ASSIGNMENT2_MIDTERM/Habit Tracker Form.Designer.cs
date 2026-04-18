namespace ASSIGNMENT2_MIDTERM
{
    partial class Habit_Tracker_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.lstHabits = new System.Windows.Forms.ListBox();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnMarkAsDone = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtHabitName
            // 
            this.txtHabitName.Location = new System.Drawing.Point(12, 220);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(100, 20);
            this.txtHabitName.TabIndex = 0;
            // 
            // lstHabits
            // 
            this.lstHabits.FormattingEnabled = true;
            this.lstHabits.Location = new System.Drawing.Point(12, 12);
            this.lstHabits.Name = "lstHabits";
            this.lstHabits.Size = new System.Drawing.Size(277, 199);
            this.lstHabits.TabIndex = 1;
            // 
            // btnAddHabit
            // 
            this.btnAddHabit.Location = new System.Drawing.Point(118, 217);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(75, 23);
            this.btnAddHabit.TabIndex = 2;
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.UseVisualStyleBackColor = true;
            this.btnAddHabit.Click += new System.EventHandler(this.btnAddHabit_Click_1);
            // 
            // btnMarkAsDone
            // 
            this.btnMarkAsDone.Location = new System.Drawing.Point(199, 217);
            this.btnMarkAsDone.Name = "btnMarkAsDone";
            this.btnMarkAsDone.Size = new System.Drawing.Size(90, 23);
            this.btnMarkAsDone.TabIndex = 2;
            this.btnMarkAsDone.Text = "Mark as Done";
            this.btnMarkAsDone.UseVisualStyleBackColor = true;
            this.btnMarkAsDone.Click += new System.EventHandler(this.btnMarkAsDone_Click);
            // 
            // Habit_Tracker_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(307, 257);
            this.Controls.Add(this.btnMarkAsDone);
            this.Controls.Add(this.btnAddHabit);
            this.Controls.Add(this.lstHabits);
            this.Controls.Add(this.txtHabitName);
            this.Name = "Habit_Tracker_Form";
            this.Text = "Habit_Tracker_Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.ListBox lstHabits;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.Button btnMarkAsDone;
    }
}