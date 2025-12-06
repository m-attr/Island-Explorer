namespace Snake.Forms
{
    partial class GameSetDifficulty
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
            this.startBTN = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.modeCB = new System.Windows.Forms.ComboBox();
            this.modeTitleLBL = new System.Windows.Forms.Label();
            this.modeDesciptionLBL = new System.Windows.Forms.Label();
            this.backBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // startBTN
            // 
            this.startBTN.Location = new System.Drawing.Point(118, 262);
            this.startBTN.Name = "startBTN";
            this.startBTN.Size = new System.Drawing.Size(146, 109);
            this.startBTN.TabIndex = 2;
            this.startBTN.Text = "Start";
            this.startBTN.UseVisualStyleBackColor = true;
            this.startBTN.Click += new System.EventHandler(this.startBTN_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("UD Digi Kyokasho NP-B", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(106, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(569, 70);
            this.label1.TabIndex = 3;
            this.label1.Text = "Choose Difficulty";
            // 
            // modeCB
            // 
            this.modeCB.FormattingEnabled = true;
            this.modeCB.Items.AddRange(new object[] {
            "Peaceful",
            "Normal",
            "Difficult",
            "Hardcore"});
            this.modeCB.Location = new System.Drawing.Point(118, 201);
            this.modeCB.Name = "modeCB";
            this.modeCB.Size = new System.Drawing.Size(146, 24);
            this.modeCB.TabIndex = 4;
            // 
            // modeTitleLBL
            // 
            this.modeTitleLBL.AutoSize = true;
            this.modeTitleLBL.BackColor = System.Drawing.Color.Transparent;
            this.modeTitleLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.modeTitleLBL.Location = new System.Drawing.Point(354, 201);
            this.modeTitleLBL.Name = "modeTitleLBL";
            this.modeTitleLBL.Size = new System.Drawing.Size(25, 26);
            this.modeTitleLBL.TabIndex = 5;
            this.modeTitleLBL.Text = "-";
            // 
            // modeDesciptionLBL
            // 
            this.modeDesciptionLBL.AutoSize = true;
            this.modeDesciptionLBL.BackColor = System.Drawing.Color.Transparent;
            this.modeDesciptionLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.modeDesciptionLBL.Location = new System.Drawing.Point(356, 262);
            this.modeDesciptionLBL.Name = "modeDesciptionLBL";
            this.modeDesciptionLBL.Size = new System.Drawing.Size(17, 17);
            this.modeDesciptionLBL.TabIndex = 6;
            this.modeDesciptionLBL.Text = "-";
            // 
            // backBTN
            // 
            this.backBTN.Location = new System.Drawing.Point(731, 399);
            this.backBTN.Name = "backBTN";
            this.backBTN.Size = new System.Drawing.Size(70, 50);
            this.backBTN.TabIndex = 7;
            this.backBTN.Text = "Back";
            this.backBTN.UseVisualStyleBackColor = true;
            this.backBTN.Click += new System.EventHandler(this.backBTN_Click);
            // 
            // GameSetDifficulty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.backBTN);
            this.Controls.Add(this.modeDesciptionLBL);
            this.Controls.Add(this.modeTitleLBL);
            this.Controls.Add(this.modeCB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.startBTN);
            this.Name = "GameSetDifficulty";
            this.Text = "GameSetting";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button startBTN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox modeCB;
        private System.Windows.Forms.Label modeTitleLBL;
        private System.Windows.Forms.Label modeDesciptionLBL;
        private System.Windows.Forms.Button backBTN;
    }
}