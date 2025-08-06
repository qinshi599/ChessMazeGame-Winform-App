namespace WinFormUseGui
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            splitContainer1 = new SplitContainer();
            PlayerPosition = new Label();
            MoveCount = new Label();
            Undo = new Button();
            Restart = new Button();
            Save = new Button();
            Load = new Button();
            GameRules = new Button();
            chessBoardPanel = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.AutoScroll = true;
            splitContainer1.Panel1.BackColor = Color.White;
            splitContainer1.Panel1.Controls.Add(PlayerPosition);
            splitContainer1.Panel1.Controls.Add(MoveCount);
            splitContainer1.Panel1.Controls.Add(Undo);
            splitContainer1.Panel1.Controls.Add(Restart);
            splitContainer1.Panel1.Controls.Add(Save);
            splitContainer1.Panel1.Controls.Add(Load);
            splitContainer1.Panel1.Controls.Add(GameRules);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.White;
            splitContainer1.Panel2.Controls.Add(chessBoardPanel);
            splitContainer1.Panel2MinSize = 50;
            splitContainer1.Size = new Size(800, 450);
            splitContainer1.SplitterDistance = 200;
            splitContainer1.TabIndex = 0;
            // 
            // PlayerPosition
            // 
            PlayerPosition.AutoSize = true;
            PlayerPosition.Font = new Font("Tw Cen MT Condensed Extra Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlayerPosition.Location = new Point(39, 85);
            PlayerPosition.Name = "PlayerPosition";
            PlayerPosition.Size = new Size(97, 20);
            PlayerPosition.TabIndex = 5;
            PlayerPosition.Text = "Your Position: ";
            // 
            // MoveCount
            // 
            MoveCount.AutoSize = true;
            MoveCount.Font = new Font("Tw Cen MT Condensed Extra Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MoveCount.Location = new Point(39, 43);
            MoveCount.Name = "MoveCount";
            MoveCount.Size = new Size(91, 20);
            MoveCount.TabIndex = 0;
            MoveCount.Text = "MoveCount: 0";
            // 
            // Undo
            // 
            Undo.Font = new Font("Tw Cen MT Condensed Extra Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Undo.Location = new Point(39, 360);
            Undo.Name = "Undo";
            Undo.Size = new Size(94, 37);
            Undo.TabIndex = 4;
            Undo.Text = "Undo";
            Undo.UseVisualStyleBackColor = true;
            Undo.Click += Undo_Click;
            // 
            // Restart
            // 
            Restart.Font = new Font("Tw Cen MT Condensed Extra Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Restart.Location = new Point(39, 306);
            Restart.Name = "Restart";
            Restart.Size = new Size(94, 33);
            Restart.TabIndex = 3;
            Restart.Text = "Restart";
            Restart.UseVisualStyleBackColor = true;
            Restart.Click += Restart_Click;
            // 
            // Save
            // 
            Save.Font = new Font("Tw Cen MT Condensed Extra Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Save.Location = new Point(39, 255);
            Save.Name = "Save";
            Save.Size = new Size(94, 31);
            Save.TabIndex = 2;
            Save.Text = "Save";
            Save.UseVisualStyleBackColor = true;
            Save.Click += Save_Click;
            // 
            // Load
            // 
            Load.Font = new Font("Tw Cen MT Condensed Extra Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Load.Location = new Point(39, 198);
            Load.Name = "Load";
            Load.Size = new Size(94, 35);
            Load.TabIndex = 1;
            Load.Text = "Load";
            Load.UseVisualStyleBackColor = true;
            Load.Click += Load_Click;
            // 
            // GameRules
            // 
            GameRules.Font = new Font("Tw Cen MT Condensed Extra Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GameRules.Location = new Point(39, 138);
            GameRules.Name = "GameRules";
            GameRules.Size = new Size(94, 39);
            GameRules.TabIndex = 0;
            GameRules.Text = "Game Rules";
            GameRules.UseVisualStyleBackColor = true;
            GameRules.Click += GameRules_Click;
            // 
            // chessBoardPanel
            // 
            chessBoardPanel.AutoSize = true;
            chessBoardPanel.BackColor = Color.White;
            chessBoardPanel.BackgroundImage = (Image)resources.GetObject("chessBoardPanel.BackgroundImage");
            chessBoardPanel.BackgroundImageLayout = ImageLayout.Stretch;
            chessBoardPanel.ColumnCount = 1;
            chessBoardPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            chessBoardPanel.Location = new Point(46, 27);
            chessBoardPanel.Name = "chessBoardPanel";
            chessBoardPanel.RowCount = 1;
            chessBoardPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            chessBoardPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            chessBoardPanel.Size = new Size(486, 370);
            chessBoardPanel.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            MinimumSize = new Size(400, 300);
            Name = "Form1";
            Text = "Master The Game!";
            Resize += Form1_Resize;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button Undo;
        private Button Restart;
        private Button Save;
        private Button Load;
        private Button GameRules;
        private Label PlayerPosition;
        private Label MoveCount;
        private TableLayoutPanel chessBoardPanel;
    }
}
