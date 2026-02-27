namespace WindowsFormsApp1
{
    partial class Form1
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
            this.loginButton = new System.Windows.Forms.Button();
            this.registerButton = new System.Windows.Forms.Button();
            this.Text = new System.Windows.Forms.Label();
            this.passwordFeild = new System.Windows.Forms.TextBox();
            this.usernameFeild = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // loginButton
            // 
            this.loginButton.AccessibleName = "loginButton";
            this.loginButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.loginButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.loginButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginButton.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.loginButton.Location = new System.Drawing.Point(348, 358);
            this.loginButton.Margin = new System.Windows.Forms.Padding(4);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(200, 84);
            this.loginButton.TabIndex = 0;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.UseWaitCursor = true;
            this.loginButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // registerButton
            // 
            this.registerButton.AccessibleName = "registerButton";
            this.registerButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.registerButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.registerButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerButton.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.registerButton.Location = new System.Drawing.Point(348, 266);
            this.registerButton.Margin = new System.Windows.Forms.Padding(4);
            this.registerButton.Name = "registerButton";
            this.registerButton.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.registerButton.Size = new System.Drawing.Size(200, 84);
            this.registerButton.TabIndex = 1;
            this.registerButton.Text = "Register";
            this.registerButton.UseVisualStyleBackColor = false;
            this.registerButton.UseWaitCursor = true;
            this.registerButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // Text
            // 
            this.Text.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Text.AutoSize = true;
            this.Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Text.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Text.Location = new System.Drawing.Point(291, 37);
            this.Text.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Text.Name = "Text";
            this.Text.Size = new System.Drawing.Size(303, 38);
            this.Text.TabIndex = 2;
            this.Text.Text = "Welcome to dissUP";
            this.Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Text.UseWaitCursor = true;
            this.Text.Click += new System.EventHandler(this.label1_Click);
            // 
            // passwordFeild
            // 
            this.passwordFeild.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.passwordFeild.BackColor = System.Drawing.Color.Silver;
            this.passwordFeild.Location = new System.Drawing.Point(159, 143);
            this.passwordFeild.Name = "passwordFeild";
            this.passwordFeild.Size = new System.Drawing.Size(579, 22);
            this.passwordFeild.TabIndex = 3;
            this.passwordFeild.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.passwordFeild.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // usernameFeild
            // 
            this.usernameFeild.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.usernameFeild.BackColor = System.Drawing.Color.Silver;
            this.usernameFeild.Location = new System.Drawing.Point(159, 98);
            this.usernameFeild.Name = "usernameFeild";
            this.usernameFeild.Size = new System.Drawing.Size(579, 22);
            this.usernameFeild.TabIndex = 4;
            this.usernameFeild.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.usernameFeild.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.Enabled = false;
            this.label1.Location = new System.Drawing.Point(414, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Username";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Silver;
            this.label2.Enabled = false;
            this.label2.Location = new System.Drawing.Point(415, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Password";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(879, 501);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.usernameFeild);
            this.Controls.Add(this.passwordFeild);
            this.Controls.Add(this.Text);
            this.Controls.Add(this.registerButton);
            this.Controls.Add(this.loginButton);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.UseWaitCursor = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Label Text;
        private System.Windows.Forms.TextBox passwordFeild;
        private System.Windows.Forms.TextBox usernameFeild;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

