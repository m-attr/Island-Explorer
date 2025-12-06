namespace Snake
{
    partial class GamePlay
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
            this.leftBTN = new System.Windows.Forms.Button();
            this.downBTN = new System.Windows.Forms.Button();
            this.upBTN = new System.Windows.Forms.Button();
            this.rightBTN = new System.Windows.Forms.Button();
            this.controlPanel = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.livesLBL = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.timerLBL = new System.Windows.Forms.Label();
            this.scoreLBL = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.levelLBL = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.fpsLBL = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.coordLBL = new System.Windows.Forms.Label();
            this.exitBTN = new System.Windows.Forms.Button();
            this.pauseBTN = new System.Windows.Forms.Button();
            this.startBTN = new System.Windows.Forms.Button();
            this.modeLBL = new System.Windows.Forms.Label();
            this.boardPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.controlPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // leftBTN
            // 
            this.leftBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leftBTN.Location = new System.Drawing.Point(202, 56);
            this.leftBTN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.leftBTN.Name = "leftBTN";
            this.leftBTN.Size = new System.Drawing.Size(35, 32);
            this.leftBTN.TabIndex = 1;
            this.leftBTN.Text = "◀";
            this.leftBTN.UseVisualStyleBackColor = true;
            this.leftBTN.Click += new System.EventHandler(this.leftBTN_Click);
            // 
            // downBTN
            // 
            this.downBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.downBTN.Location = new System.Drawing.Point(273, 100);
            this.downBTN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.downBTN.Name = "downBTN";
            this.downBTN.Size = new System.Drawing.Size(35, 32);
            this.downBTN.TabIndex = 3;
            this.downBTN.Text = "▼";
            this.downBTN.UseVisualStyleBackColor = true;
            this.downBTN.Click += new System.EventHandler(this.downBTN_Click);
            // 
            // upBTN
            // 
            this.upBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.upBTN.Location = new System.Drawing.Point(273, 17);
            this.upBTN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.upBTN.Name = "upBTN";
            this.upBTN.Size = new System.Drawing.Size(35, 31);
            this.upBTN.TabIndex = 4;
            this.upBTN.Text = "▲";
            this.upBTN.UseVisualStyleBackColor = true;
            this.upBTN.Click += new System.EventHandler(this.upBTN_Click);
            // 
            // rightBTN
            // 
            this.rightBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rightBTN.Location = new System.Drawing.Point(354, 57);
            this.rightBTN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rightBTN.Name = "rightBTN";
            this.rightBTN.Size = new System.Drawing.Size(35, 32);
            this.rightBTN.TabIndex = 5;
            this.rightBTN.Text = "▶";
            this.rightBTN.UseVisualStyleBackColor = true;
            this.rightBTN.Click += new System.EventHandler(this.rightBTN_Click);
            // 
            // controlPanel
            // 
            this.controlPanel.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.controlPanel.Controls.Add(this.button1);
            this.controlPanel.Controls.Add(this.label5);
            this.controlPanel.Controls.Add(this.livesLBL);
            this.controlPanel.Controls.Add(this.label3);
            this.controlPanel.Controls.Add(this.timerLBL);
            this.controlPanel.Controls.Add(this.scoreLBL);
            this.controlPanel.Controls.Add(this.label1);
            this.controlPanel.Controls.Add(this.levelLBL);
            this.controlPanel.Controls.Add(this.label2);
            this.controlPanel.Controls.Add(this.rightBTN);
            this.controlPanel.Controls.Add(this.fpsLBL);
            this.controlPanel.Controls.Add(this.downBTN);
            this.controlPanel.Controls.Add(this.label4);
            this.controlPanel.Controls.Add(this.leftBTN);
            this.controlPanel.Controls.Add(this.coordLBL);
            this.controlPanel.Controls.Add(this.exitBTN);
            this.controlPanel.Controls.Add(this.upBTN);
            this.controlPanel.Controls.Add(this.pauseBTN);
            this.controlPanel.Controls.Add(this.startBTN);
            this.controlPanel.Controls.Add(this.modeLBL);
            this.controlPanel.Location = new System.Drawing.Point(0, 130);
            this.controlPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(816, 151);
            this.controlPanel.TabIndex = 18;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.label5.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label5.Location = new System.Drawing.Point(433, 107);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 24);
            this.label5.TabIndex = 44;
            this.label5.Text = "Your Lives:";
            // 
            // livesLBL
            // 
            this.livesLBL.AutoSize = true;
            this.livesLBL.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.livesLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.livesLBL.Location = new System.Drawing.Point(564, 107);
            this.livesLBL.Name = "livesLBL";
            this.livesLBL.Size = new System.Drawing.Size(58, 24);
            this.livesLBL.TabIndex = 43;
            this.livesLBL.Text = "lives";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label3.Location = new System.Drawing.Point(22, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 24);
            this.label3.TabIndex = 21;
            this.label3.Text = "Timer";
            // 
            // timerLBL
            // 
            this.timerLBL.AutoSize = true;
            this.timerLBL.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.timerLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.timerLBL.Location = new System.Drawing.Point(109, 76);
            this.timerLBL.Name = "timerLBL";
            this.timerLBL.Size = new System.Drawing.Size(23, 22);
            this.timerLBL.TabIndex = 20;
            this.timerLBL.Text = "0";
            // 
            // scoreLBL
            // 
            this.scoreLBL.AutoSize = true;
            this.scoreLBL.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.scoreLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.scoreLBL.Location = new System.Drawing.Point(109, 48);
            this.scoreLBL.Name = "scoreLBL";
            this.scoreLBL.Size = new System.Drawing.Size(23, 22);
            this.scoreLBL.TabIndex = 24;
            this.scoreLBL.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.Location = new System.Drawing.Point(22, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 24);
            this.label1.TabIndex = 25;
            this.label1.Text = "Score";
            // 
            // levelLBL
            // 
            this.levelLBL.AutoSize = true;
            this.levelLBL.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.levelLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.levelLBL.Location = new System.Drawing.Point(109, 20);
            this.levelLBL.Name = "levelLBL";
            this.levelLBL.Size = new System.Drawing.Size(23, 22);
            this.levelLBL.TabIndex = 26;
            this.levelLBL.Text = "1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label2.Location = new System.Drawing.Point(22, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 24);
            this.label2.TabIndex = 27;
            this.label2.Text = "Level";
            // 
            // fpsLBL
            // 
            this.fpsLBL.AutoSize = true;
            this.fpsLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.fpsLBL.Location = new System.Drawing.Point(106, 107);
            this.fpsLBL.Name = "fpsLBL";
            this.fpsLBL.Size = new System.Drawing.Size(19, 20);
            this.fpsLBL.TabIndex = 28;
            this.fpsLBL.Text = "-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label4.Location = new System.Drawing.Point(25, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 24);
            this.label4.TabIndex = 30;
            this.label4.Text = "FPS";
            // 
            // coordLBL
            // 
            this.coordLBL.AutoSize = true;
            this.coordLBL.Location = new System.Drawing.Point(314, 100);
            this.coordLBL.Name = "coordLBL";
            this.coordLBL.Size = new System.Drawing.Size(32, 16);
            this.coordLBL.TabIndex = 32;
            this.coordLBL.Text = "(0,0)";
            // 
            // exitBTN
            // 
            this.exitBTN.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.exitBTN.Location = new System.Drawing.Point(695, 109);
            this.exitBTN.Margin = new System.Windows.Forms.Padding(4);
            this.exitBTN.Name = "exitBTN";
            this.exitBTN.Size = new System.Drawing.Size(100, 28);
            this.exitBTN.TabIndex = 29;
            this.exitBTN.Text = "Exit";
            this.exitBTN.UseVisualStyleBackColor = true;
            this.exitBTN.Click += new System.EventHandler(this.exitBTN_Click);
            // 
            // pauseBTN
            // 
            this.pauseBTN.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.pauseBTN.Location = new System.Drawing.Point(695, 64);
            this.pauseBTN.Margin = new System.Windows.Forms.Padding(4);
            this.pauseBTN.Name = "pauseBTN";
            this.pauseBTN.Size = new System.Drawing.Size(100, 28);
            this.pauseBTN.TabIndex = 23;
            this.pauseBTN.Text = "Pause";
            this.pauseBTN.UseVisualStyleBackColor = true;
            this.pauseBTN.Click += new System.EventHandler(this.pauseBTN_Click);
            // 
            // startBTN
            // 
            this.startBTN.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.startBTN.Location = new System.Drawing.Point(695, 19);
            this.startBTN.Margin = new System.Windows.Forms.Padding(4);
            this.startBTN.Name = "startBTN";
            this.startBTN.Size = new System.Drawing.Size(100, 28);
            this.startBTN.TabIndex = 22;
            this.startBTN.Text = "Start";
            this.startBTN.UseVisualStyleBackColor = true;
            this.startBTN.Click += new System.EventHandler(this.startBTN_Click);
            // 
            // modeLBL
            // 
            this.modeLBL.AutoSize = true;
            this.modeLBL.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.modeLBL.Location = new System.Drawing.Point(244, 65);
            this.modeLBL.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.modeLBL.Name = "modeLBL";
            this.modeLBL.Size = new System.Drawing.Size(105, 24);
            this.modeLBL.TabIndex = 6;
            this.modeLBL.Text = "modeLBL";
            // 
            // boardPanel
            // 
            this.boardPanel.BackColor = System.Drawing.Color.White;
            this.boardPanel.Location = new System.Drawing.Point(0, 1);
            this.boardPanel.Margin = new System.Windows.Forms.Padding(4);
            this.boardPanel.Name = "boardPanel";
            this.boardPanel.Size = new System.Drawing.Size(267, 123);
            this.boardPanel.TabIndex = 19;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("UD Digi Kyokasho NK-B", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.button1.Location = new System.Drawing.Point(652, 109);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(35, 28);
            this.button1.TabIndex = 45;
            this.button1.Text = "?";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // GamePlay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.ForestGreen;
            this.ClientSize = new System.Drawing.Size(1022, 281);
            this.Controls.Add(this.boardPanel);
            this.Controls.Add(this.controlPanel);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "GamePlay";
            this.Text = "Snake Game";
            this.controlPanel.ResumeLayout(false);
            this.controlPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel controlPanel;
        private System.Windows.Forms.Panel boardPanel;
        public System.Windows.Forms.Label coordLBL;
        public System.Windows.Forms.Button leftBTN;
        public System.Windows.Forms.Button downBTN;
        public System.Windows.Forms.Button upBTN;
        public System.Windows.Forms.Button rightBTN;
        public System.Windows.Forms.Label modeLBL;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label timerLBL;
        public System.Windows.Forms.Button pauseBTN;
        public System.Windows.Forms.Button startBTN;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label scoreLBL;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label levelLBL;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Button exitBTN;
        public System.Windows.Forms.Label fpsLBL;
        public System.Windows.Forms.Label livesLBL;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Button button1;
    }
}

