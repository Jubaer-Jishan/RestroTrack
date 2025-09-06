using System.Drawing;

namespace manager_login
{
    partial class manager_login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.login_panel = new System.Windows.Forms.Panel();
            this.showPassword = new System.Windows.Forms.CheckBox();
            this.login_btn = new System.Windows.Forms.Button();
            this.password = new System.Windows.Forms.TextBox();
            this.welcome_label = new System.Windows.Forms.Label();
            this.instruction_label = new System.Windows.Forms.Label();
            this.next_btn01 = new System.Windows.Forms.Button();
            this.login_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // login_panel
            // 
            this.login_panel.BackColor = System.Drawing.Color.White;
            this.login_panel.Controls.Add(this.instruction_label);
            this.login_panel.Controls.Add(this.welcome_label);
            this.login_panel.Controls.Add(this.showPassword);
            this.login_panel.Controls.Add(this.login_btn);
            this.login_panel.Controls.Add(this.password);
            this.login_panel.Location = new System.Drawing.Point(240, 150);
            this.login_panel.Name = "login_panel";
            this.login_panel.Size = new System.Drawing.Size(420, 260);
            this.login_panel.TabIndex = 0;
            this.login_panel.Paint += new System.Windows.Forms.PaintEventHandler(this.login_panel_Paint);
            // 
            // showPassword
            // 
            this.showPassword.AutoSize = true;
            this.showPassword.BackColor = System.Drawing.Color.Transparent;
            this.showPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.showPassword.ForeColor = System.Drawing.Color.Gray;
            this.showPassword.Location = new System.Drawing.Point(30, 136);
            this.showPassword.Name = "showPassword";
            this.showPassword.Size = new System.Drawing.Size(132, 24);
            this.showPassword.TabIndex = 2;
            this.showPassword.Text = "Show Password";
            this.showPassword.UseVisualStyleBackColor = false;
            // 
            // login_btn
            // 
            this.login_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.login_btn.FlatAppearance.BorderSize = 0;
            this.login_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.login_btn.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.login_btn.ForeColor = System.Drawing.Color.White;
            this.login_btn.Location = new System.Drawing.Point(30, 180);
            this.login_btn.Name = "login_btn";
            this.login_btn.Size = new System.Drawing.Size(360, 45);
            this.login_btn.TabIndex = 3;
            this.login_btn.Text = "Log In";
            this.login_btn.UseVisualStyleBackColor = false;
            // 
            // password
            // 
            this.password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.password.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.password.Location = new System.Drawing.Point(30, 100);
            this.password.Name = "password";
            this.password.PasswordChar = '●';
            this.password.Size = new System.Drawing.Size(360, 32);
            this.password.TabIndex = 1;
            this.password.UseSystemPasswordChar = true;
            // 
            // welcome_label
            // 
            this.welcome_label.AutoSize = true;
            this.welcome_label.BackColor = System.Drawing.Color.Transparent;
            this.welcome_label.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcome_label.Location = new System.Drawing.Point(147, 20);
            this.welcome_label.Name = "welcome_label";
            this.welcome_label.Size = new System.Drawing.Size(178, 51);
            this.welcome_label.TabIndex = 5;
            this.welcome_label.Text = "Welcome";
            // 
            // instruction_label
            // 
            this.instruction_label.AutoSize = true;
            this.instruction_label.BackColor = System.Drawing.Color.Transparent;
            this.instruction_label.Location = new System.Drawing.Point(97, 60);
            this.instruction_label.Name = "instruction_label";
            this.instruction_label.Size = new System.Drawing.Size(238, 23);
            this.instruction_label.TabIndex = 6;
            this.instruction_label.Text = "Enter your manager password";
            this.instruction_label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // next_btn01
            // 
            this.next_btn01.Location = new System.Drawing.Point(674, 409);
            this.next_btn01.Name = "next_btn01";
            this.next_btn01.Size = new System.Drawing.Size(106, 52);
            this.next_btn01.TabIndex = 1;
            this.next_btn01.Text = "next";
            this.next_btn01.UseVisualStyleBackColor = true;
            this.next_btn01.Click += new System.EventHandler(this.next_btn01_Click);
            // 
            // manager_login
            // 
            this.AcceptButton = this.login_btn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(802, 473);
            this.Controls.Add(this.next_btn01);
            this.Controls.Add(this.login_panel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "manager_login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manager Login";
            this.Load += new System.EventHandler(this.manager_login_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.manager_login_Paint);
            this.login_panel.ResumeLayout(false);
            this.login_panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel login_panel;
        private System.Windows.Forms.Button login_btn;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.CheckBox showPassword;
        private System.Windows.Forms.Label instruction_label;
        private System.Windows.Forms.Label welcome_label;
        private System.Windows.Forms.Button next_btn01;
    }
}
