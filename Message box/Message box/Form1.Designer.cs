namespace Message_box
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
            this.messagebutton = new System.Windows.Forms.Button();
            this.TextBoxRezultat = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // messagebutton
            // 
            this.messagebutton.Location = new System.Drawing.Point(302, 349);
            this.messagebutton.Name = "messagebutton";
            this.messagebutton.Size = new System.Drawing.Size(140, 32);
            this.messagebutton.TabIndex = 0;
            this.messagebutton.Text = "Otvorite MessageBox";
            this.messagebutton.UseVisualStyleBackColor = true;
            this.messagebutton.Click += new System.EventHandler(this.messagebutton_Click);
            // 
            // TextBoxRezultat
            // 
            this.TextBoxRezultat.Location = new System.Drawing.Point(153, 92);
            this.TextBoxRezultat.Multiline = true;
            this.TextBoxRezultat.Name = "TextBoxRezultat";
            this.TextBoxRezultat.Size = new System.Drawing.Size(443, 196);
            this.TextBoxRezultat.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TextBoxRezultat);
            this.Controls.Add(this.messagebutton);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button messagebutton;
        private System.Windows.Forms.TextBox TextBoxRezultat;
    }
}

