namespace FavouriteLanguagesApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ListBox lstLanguages;
        private System.Windows.Forms.TextBox txtLanguage;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblRemoved;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lstLanguages = new ListBox();
            txtLanguage = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lblRemoved = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(197, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(458, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Favourite Programming Languages";
            // 
            // lstLanguages
            // 
            lstLanguages.FormattingEnabled = true;
            lstLanguages.Items.AddRange(new object[] { "C#", "Python", "Java", "JavaScript", "Go" });
            lstLanguages.Location = new Point(269, 44);
            lstLanguages.Name = "lstLanguages";
            lstLanguages.Size = new Size(300, 172);
            lstLanguages.TabIndex = 1;
            // 
            // txtLanguage
            // 
            txtLanguage.Location = new Point(269, 222);
            txtLanguage.Name = "txtLanguage";
            txtLanguage.Size = new Size(300, 34);
            txtLanguage.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Blue;
            btnAdd.Location = new Point(291, 262);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 40);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Language";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.IndianRed;
            btnRemove.Location = new Point(417, 262);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(120, 40);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblRemoved
            // 
            lblRemoved.AutoSize = true;
            lblRemoved.ForeColor = Color.DarkRed;
            lblRemoved.Location = new Point(20, 330);
            lblRemoved.Name = "lblRemoved";
            lblRemoved.Size = new Size(0, 28);
            lblRemoved.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 480);
            Controls.Add(lblTitle);
            Controls.Add(lstLanguages);
            Controls.Add(txtLanguage);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(lblRemoved);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Favourite Programming Languages";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
