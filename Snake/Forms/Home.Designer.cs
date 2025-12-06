namespace Snake
{
    partial class Home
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
            this.newGameBTN = new System.Windows.Forms.Button();
            this.leaderboardBTN = new System.Windows.Forms.Button();
            this.creditBTN = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.exitBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // newGameBTN
            // 
            this.newGameBTN.Location = new System.Drawing.Point(179, 280);
            this.newGameBTN.Name = "newGameBTN";
            this.newGameBTN.Size = new System.Drawing.Size(150, 70);
            this.newGameBTN.TabIndex = 1;
            this.newGameBTN.Text = "New Game";
            this.newGameBTN.UseVisualStyleBackColor = true;
            this.newGameBTN.Click += new System.EventHandler(this.newGameBTN_Click);
            // 
            // leaderboardBTN
            // 
            this.leaderboardBTN.Location = new System.Drawing.Point(465, 280);
            this.leaderboardBTN.Name = "leaderboardBTN";
            this.leaderboardBTN.Size = new System.Drawing.Size(150, 70);
            this.leaderboardBTN.TabIndex = 3;
            this.leaderboardBTN.Text = "Leaderboard";
            this.leaderboardBTN.UseVisualStyleBackColor = true;
            this.leaderboardBTN.Click += new System.EventHandler(this.leaderboardBTN_Click);
            // 
            // creditBTN
            // 
            this.creditBTN.Location = new System.Drawing.Point(731, 400);
            this.creditBTN.Name = "creditBTN";
            this.creditBTN.Size = new System.Drawing.Size(70, 50);
            this.creditBTN.TabIndex = 5;
            this.creditBTN.Text = "Credits";
            this.creditBTN.UseVisualStyleBackColor = true;
            this.creditBTN.Click += new System.EventHandler(this.creditBTN_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("UD Digi Kyokasho NP-B", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(68, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(673, 92);
            this.label1.TabIndex = 6;
            this.label1.Text = "Island Explorer";
            // 
            // exitBTN
            // 
            this.exitBTN.Location = new System.Drawing.Point(-1, 400);
            this.exitBTN.Name = "exitBTN";
            this.exitBTN.Size = new System.Drawing.Size(70, 50);
            this.exitBTN.TabIndex = 7;
            this.exitBTN.Text = "Exit";
            this.exitBTN.UseVisualStyleBackColor = true;
            this.exitBTN.Click += new System.EventHandler(this.exitBTN_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.exitBTN);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.creditBTN);
            this.Controls.Add(this.leaderboardBTN);
            this.Controls.Add(this.newGameBTN);
            this.Name = "Home";
            this.Text = "Home";
            this.Load += new System.EventHandler(this.Home_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button newGameBTN;
        private System.Windows.Forms.Button leaderboardBTN;
        private System.Windows.Forms.Button creditBTN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button exitBTN;
    }
}