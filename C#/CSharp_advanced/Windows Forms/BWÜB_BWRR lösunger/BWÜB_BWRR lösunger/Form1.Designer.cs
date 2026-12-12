namespace BWÜB_BWRR_lösunger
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
            menuStrip1 = new MenuStrip();
            resetToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            comboBoxchoice = new ComboBox();
            label1 = new Label();
            Results = new Label();
            ResultText = new Label();
            a = new Label();
            b = new Label();
            textBoxa = new TextBox();
            textBoxb = new TextBox();
            buttonC = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { resetToolStripMenuItem, exitToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(401, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // resetToolStripMenuItem
            // 
            resetToolStripMenuItem.Name = "resetToolStripMenuItem";
            resetToolStripMenuItem.Size = new Size(47, 20);
            resetToolStripMenuItem.Text = "Reset";
            resetToolStripMenuItem.Click += resetToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(37, 20);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // comboBoxchoice
            // 
            comboBoxchoice.FormattingEnabled = true;
            comboBoxchoice.Items.AddRange(new object[] { "(default)", "a+b=c" });
            comboBoxchoice.Location = new Point(268, 27);
            comboBoxchoice.Name = "comboBoxchoice";
            comboBoxchoice.Size = new Size(121, 23);
            comboBoxchoice.TabIndex = 1;
            comboBoxchoice.Text = "(default)";
            comboBoxchoice.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // Results
            // 
            Results.BackColor = SystemColors.ButtonFace;
            Results.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Results.Location = new Point(268, 168);
            Results.Name = "Results";
            Results.Size = new Size(121, 28);
            Results.TabIndex = 2;
            Results.Text = "Results";
            Results.TextAlign = ContentAlignment.TopCenter;
            Results.UseMnemonic = false;
            Results.Visible = false;
            Results.Click += Results_Click;
            // 
            // ResultText
            // 
            ResultText.BackColor = SystemColors.ButtonFace;
            ResultText.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ResultText.Location = new Point(268, 196);
            ResultText.Name = "ResultText";
            ResultText.Size = new Size(121, 44);
            ResultText.TabIndex = 3;
            ResultText.TextAlign = ContentAlignment.TopCenter;
            ResultText.UseMnemonic = false;
            ResultText.Click += ResultText_Click;
            // 
            // a
            // 
            a.AutoSize = true;
            a.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            a.Location = new Point(12, 27);
            a.Name = "a";
            a.Size = new Size(45, 25);
            a.TabIndex = 4;
            a.Text = "a = ";
            a.Visible = false;
            a.Click += a_Click;
            // 
            // b
            // 
            b.AutoSize = true;
            b.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            b.Location = new Point(12, 52);
            b.Name = "b";
            b.Size = new Size(46, 25);
            b.TabIndex = 5;
            b.Text = "b = ";
            b.Visible = false;
            b.Click += label4_Click;
            // 
            // textBoxa
            // 
            textBoxa.Location = new Point(63, 29);
            textBoxa.Name = "textBoxa";
            textBoxa.Size = new Size(100, 23);
            textBoxa.TabIndex = 6;
            textBoxa.Visible = false;
            textBoxa.TextChanged += textBoxa_TextChanged;
            // 
            // textBoxb
            // 
            textBoxb.Location = new Point(63, 54);
            textBoxb.Name = "textBoxb";
            textBoxb.Size = new Size(100, 23);
            textBoxb.TabIndex = 7;
            textBoxb.Visible = false;
            textBoxb.TextChanged += textBoxb_TextChanged;
            // 
            // buttonC
            // 
            buttonC.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonC.Location = new Point(277, 151);
            buttonC.Name = "buttonC";
            buttonC.Size = new Size(99, 23);
            buttonC.TabIndex = 8;
            buttonC.Text = "Calculate c";
            buttonC.UseVisualStyleBackColor = true;
            buttonC.Visible = false;
            buttonC.Click += buttonC_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 249);
            Controls.Add(buttonC);
            Controls.Add(textBoxb);
            Controls.Add(textBoxa);
            Controls.Add(b);
            Controls.Add(a);
            Controls.Add(ResultText);
            Controls.Add(Results);
            Controls.Add(comboBoxchoice);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BWÜB Calculation";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ComboBox comboBoxchoice;
        private Label label1;
        protected Label Results;
        protected Label ResultText;
        private Label a;
        private Label b;
        private TextBox textBoxa;
        private TextBox textBoxb;
        private Button buttonC;
        private ToolStripMenuItem resetToolStripMenuItem;
    }
}
