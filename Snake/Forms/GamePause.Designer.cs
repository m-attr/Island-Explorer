namespace Snake.Forms
{
    partial class GamePause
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
            this.continueBTN = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // continueBTN
            // 
            this.continueBTN.Location = new System.Drawing.Point(320, 243);
            this.continueBTN.Name = "continueBTN";
            this.continueBTN.Size = new System.Drawing.Size(146, 109);
            this.continueBTN.TabIndex = 0;
            this.continueBTN.Text = "Continue";
            this.continueBTN.UseVisualStyleBackColor = true;
            this.continueBTN.Click += new System.EventHandler(this.continueBTN_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("UD Digi Kyokasho NP-B", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(175, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(449, 70);
            this.label1.TabIndex = 4;
            this.label1.Text = "Game Paused";
            // 
            // GamePause
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.continueBTN);
            this.Name = "GamePause";
            this.Text = "GamePause";
            this.Load += new System.EventHandler(this.GamePause_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button continueBTN;
        private System.Windows.Forms.Label label1;
    }
}