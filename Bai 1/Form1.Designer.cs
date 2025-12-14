namespace Bai_1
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.body_txt = new System.Windows.Forms.RichTextBox();
            this.subject_txt = new System.Windows.Forms.TextBox();
            this.to_Text = new System.Windows.Forms.TextBox();
            this.from_Text = new System.Windows.Forms.TextBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.body_txt);
            this.panel1.Controls.Add(this.subject_txt);
            this.panel1.Controls.Add(this.to_Text);
            this.panel1.Controls.Add(this.from_Text);
            this.panel1.Location = new System.Drawing.Point(205, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(717, 609);
            this.panel1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "label3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "To:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "From: ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // body_txt
            // 
            this.body_txt.Location = new System.Drawing.Point(137, 241);
            this.body_txt.Name = "body_txt";
            this.body_txt.Size = new System.Drawing.Size(552, 332);
            this.body_txt.TabIndex = 3;
            this.body_txt.Text = "";
            this.body_txt.TextChanged += new System.EventHandler(this.body_txt_TextChanged);
            // 
            // subject_txt
            // 
            this.subject_txt.Location = new System.Drawing.Point(137, 166);
            this.subject_txt.Multiline = true;
            this.subject_txt.Name = "subject_txt";
            this.subject_txt.Size = new System.Drawing.Size(552, 46);
            this.subject_txt.TabIndex = 2;
            this.subject_txt.TextChanged += new System.EventHandler(this.subject_txt_TextChanged);
            // 
            // to_Text
            // 
            this.to_Text.Location = new System.Drawing.Point(137, 93);
            this.to_Text.Multiline = true;
            this.to_Text.Name = "to_Text";
            this.to_Text.Size = new System.Drawing.Size(359, 40);
            this.to_Text.TabIndex = 1;
            this.to_Text.TextChanged += new System.EventHandler(this.to_Text_TextChanged);
            // 
            // from_Text
            // 
            this.from_Text.Location = new System.Drawing.Point(137, 22);
            this.from_Text.Multiline = true;
            this.from_Text.Name = "from_Text";
            this.from_Text.Size = new System.Drawing.Size(359, 44);
            this.from_Text.TabIndex = 0;
            this.from_Text.TextChanged += new System.EventHandler(this.from_Text_TextChanged);
            // 
            // btn_send
            // 
            this.btn_send.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_send.Location = new System.Drawing.Point(24, 37);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(164, 54);
            this.btn_send.TabIndex = 1;
            this.btn_send.Text = "SEND";
            this.btn_send.UseVisualStyleBackColor = false;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(958, 671);
            this.Controls.Add(this.btn_send);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox body_txt;
        private System.Windows.Forms.TextBox subject_txt;
        private System.Windows.Forms.TextBox to_Text;
        private System.Windows.Forms.TextBox from_Text;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

