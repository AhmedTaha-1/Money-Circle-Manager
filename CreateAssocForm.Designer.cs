namespace Money_Circle_Manager
{
    partial class CreateAssocForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateAssocForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.AssName = new Guna.UI2.WinForms.Guna2TextBox();
            this.Amount = new Guna.UI2.WinForms.Guna2TextBox();
            this.numMembers = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.btnCreateAndGo = new Guna.UI2.WinForms.Guna2Button();
            this.DateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.numMembers)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // AssName
            // 
            this.AssName.BorderColor = System.Drawing.Color.Blue;
            this.AssName.BorderRadius = 15;
            this.AssName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.AssName.DefaultText = "";
            this.AssName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.AssName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.AssName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.AssName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.AssName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            resources.ApplyResources(this.AssName, "AssName");
            this.AssName.ForeColor = System.Drawing.Color.Black;
            this.AssName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.AssName.Name = "AssName";
            this.AssName.PlaceholderText = "";
            this.AssName.SelectedText = "";
            this.AssName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Amount
            // 
            this.Amount.BorderColor = System.Drawing.Color.Blue;
            this.Amount.BorderRadius = 15;
            this.Amount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Amount.DefaultText = "";
            this.Amount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Amount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Amount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Amount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Amount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            resources.ApplyResources(this.Amount, "Amount");
            this.Amount.ForeColor = System.Drawing.Color.Black;
            this.Amount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Amount.Name = "Amount";
            this.Amount.PlaceholderText = "";
            this.Amount.SelectedText = "";
            this.Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // numMembers
            // 
            this.numMembers.BackColor = System.Drawing.Color.Transparent;
            this.numMembers.BorderColor = System.Drawing.Color.Blue;
            this.numMembers.BorderRadius = 15;
            this.numMembers.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.numMembers, "numMembers");
            this.numMembers.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMembers.Name = "numMembers";
            this.numMembers.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.numMembers.UpDownButtonForeColor = System.Drawing.Color.White;
            this.numMembers.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnCreateAndGo
            // 
            this.btnCreateAndGo.BorderRadius = 30;
            this.btnCreateAndGo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateAndGo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateAndGo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateAndGo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreateAndGo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            resources.ApplyResources(this.btnCreateAndGo, "btnCreateAndGo");
            this.btnCreateAndGo.ForeColor = System.Drawing.Color.White;
            this.btnCreateAndGo.HoverState.FillColor = System.Drawing.Color.Blue;
            this.btnCreateAndGo.Name = "btnCreateAndGo";
            this.btnCreateAndGo.Click += new System.EventHandler(this.btnCreateAndGo_Click);
            // 
            // DateTimePicker
            // 
            this.DateTimePicker.BackColor = System.Drawing.Color.Transparent;
            this.DateTimePicker.BorderColor = System.Drawing.Color.MidnightBlue;
            this.DateTimePicker.BorderRadius = 15;
            this.DateTimePicker.Checked = true;
            this.DateTimePicker.FillColor = System.Drawing.Color.White;
            resources.ApplyResources(this.DateTimePicker, "DateTimePicker");
            this.DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateTimePicker.Name = "DateTimePicker";
            this.DateTimePicker.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DateTimePicker.Value = new System.DateTime(2026, 4, 16, 19, 19, 10, 4);
            // 
            // guna2GradientPanel1
            // 
            resources.ApplyResources(this.guna2GradientPanel1, "guna2GradientPanel1");
            this.guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            // 
            // CreateAssocForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2GradientPanel1);
            this.Controls.Add(this.DateTimePicker);
            this.Controls.Add(this.btnCreateAndGo);
            this.Controls.Add(this.numMembers);
            this.Controls.Add(this.Amount);
            this.Controls.Add(this.AssName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "CreateAssocForm";
            ((System.ComponentModel.ISupportInitialize)(this.numMembers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox AssName;
        private Guna.UI2.WinForms.Guna2TextBox Amount;
        private Guna.UI2.WinForms.Guna2NumericUpDown numMembers;
        private Guna.UI2.WinForms.Guna2Button btnCreateAndGo;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateTimePicker;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
    }
}