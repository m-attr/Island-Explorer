namespace Snake.Forms
{
    partial class Leaderboard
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
            this.leaderboardDGV = new System.Windows.Forms.DataGridView();
            this.backBTN = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.leaderboardDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // leaderboardDGV
            // 
            this.leaderboardDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.leaderboardDGV.Location = new System.Drawing.Point(172, 50);
            this.leaderboardDGV.Name = "leaderboardDGV";
            this.leaderboardDGV.RowHeadersWidth = 51;
            this.leaderboardDGV.RowTemplate.Height = 24;
            this.leaderboardDGV.Size = new System.Drawing.Size(467, 331);
            this.leaderboardDGV.TabIndex = 0;
            // 
            // backBTN
            // 
            this.backBTN.Location = new System.Drawing.Point(732, 401);
            this.backBTN.Name = "backBTN";
            this.backBTN.Size = new System.Drawing.Size(70, 50);
            this.backBTN.TabIndex = 6;
            this.backBTN.Text = "Back";
            this.backBTN.UseVisualStyleBackColor = true;
            this.backBTN.Click += new System.EventHandler(this.backBTN_Click);
            // 
            // Leaderboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.backBTN);
            this.Controls.Add(this.leaderboardDGV);
            this.Name = "Leaderboard";
            this.Text = "Leaderboard";
            ((System.ComponentModel.ISupportInitialize)(this.leaderboardDGV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView leaderboardDGV;
        private System.Windows.Forms.Button backBTN;
    }
}