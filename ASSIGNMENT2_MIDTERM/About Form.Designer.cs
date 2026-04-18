namespace ASSIGNMENT2_MIDTERM
{
    partial class About_Form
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
            this.lblSystemDescription = new System.Windows.Forms.TextBox();
            this.lblDeveloper = new System.Windows.Forms.TextBox();
            this.lblVersion = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblSystemDescription
            // 
            this.lblSystemDescription.Location = new System.Drawing.Point(12, 12);
            this.lblSystemDescription.Name = "lblSystemDescription";
            this.lblSystemDescription.ReadOnly = true;
            this.lblSystemDescription.Size = new System.Drawing.Size(191, 20);
            this.lblSystemDescription.TabIndex = 0;
            // 
            // lblDeveloper
            // 
            this.lblDeveloper.Location = new System.Drawing.Point(12, 38);
            this.lblDeveloper.Name = "lblDeveloper";
            this.lblDeveloper.ReadOnly = true;
            this.lblDeveloper.Size = new System.Drawing.Size(191, 20);
            this.lblDeveloper.TabIndex = 0;
            this.lblDeveloper.TextChanged += new System.EventHandler(this.lblDeveloper_TextChanged);
            // 
            // lblVersion
            // 
            this.lblVersion.Location = new System.Drawing.Point(12, 64);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.ReadOnly = true;
            this.lblVersion.Size = new System.Drawing.Size(191, 20);
            this.lblVersion.TabIndex = 0;
            this.lblVersion.TextChanged += new System.EventHandler(this.lblDeveloper_TextChanged);
            // 
            // About_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(219, 102);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblDeveloper);
            this.Controls.Add(this.lblSystemDescription);
            this.Name = "About_Form";
            this.Text = "About_Form";
            this.Load += new System.EventHandler(this.About_Form_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox lblSystemDescription;
        private System.Windows.Forms.TextBox lblDeveloper;
        private System.Windows.Forms.TextBox lblVersion;
    }
}