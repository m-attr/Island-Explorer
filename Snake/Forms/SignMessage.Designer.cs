namespace Snake.Forms
{
    partial class SignMessage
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
            this.textLBL = new System.Windows.Forms.Label();
            this.closeBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textLBL
            // 
            this.textLBL.AutoSize = true;
            this.textLBL.BackColor = System.Drawing.Color.Transparent;
            this.textLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.textLBL.Location = new System.Drawing.Point(191, 67);
            this.textLBL.Name = "textLBL";
            this.textLBL.Size = new System.Drawing.Size(65, 20);
            this.textLBL.TabIndex = 0;
            this.textLBL.Text = "label1";
            // 
            // closeBTN
            // 
            this.closeBTN.Location = new System.Drawing.Point(347, 325);
            this.closeBTN.Name = "closeBTN";
            this.closeBTN.Size = new System.Drawing.Size(95, 42);
            this.closeBTN.TabIndex = 1;
            this.closeBTN.Text = "Close";
            this.closeBTN.UseVisualStyleBackColor = true;
            this.closeBTN.Click += new System.EventHandler(this.closeBTN_Click);
            // 
            // SignMessage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.closeBTN);
            this.Controls.Add(this.textLBL);
            this.Name = "SignMessage";
            this.Text = "SignMessage";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label textLBL;
        private System.Windows.Forms.Button closeBTN;
    }
}