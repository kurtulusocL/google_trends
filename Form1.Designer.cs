namespace GoogleTrends
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lsbTrends = new ListBox();
            cmbCountries = new ComboBox();
            SuspendLayout();
            // 
            // lsbTrends
            // 
            lsbTrends.FormattingEnabled = true;
            lsbTrends.Location = new Point(12, 12);
            lsbTrends.Name = "lsbTrends";
            lsbTrends.Size = new Size(1056, 544);
            lsbTrends.TabIndex = 0;
            // 
            // cmbCountries
            // 
            cmbCountries.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountries.FlatStyle = FlatStyle.Popup;
            cmbCountries.FormattingEnabled = true;
            cmbCountries.Location = new Point(1074, 12);
            cmbCountries.Name = "cmbCountries";
            cmbCountries.Size = new Size(249, 28);
            cmbCountries.TabIndex = 1;
            cmbCountries.SelectedIndexChanged += cmbCountries_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1335, 578);
            Controls.Add(cmbCountries);
            Controls.Add(lsbTrends);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lsbTrends;
        private ComboBox cmbCountries;
    }
}
