namespace WebPConverterWindowsApp
{
    partial class MainForm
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
            DeleteAfter_checkBox = new CheckBox();
            DropZone = new Label();
            label1 = new Label();
            label2 = new Label();
            QualityNumericUpDown = new NumericUpDown();
            ShowLogButton = new Button();
            label3 = new Label();
            LogTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)QualityNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // DeleteAfter_checkBox
            // 
            DeleteAfter_checkBox.AutoSize = true;
            DeleteAfter_checkBox.Location = new Point(282, 313);
            DeleteAfter_checkBox.Name = "DeleteAfter_checkBox";
            DeleteAfter_checkBox.Size = new Size(28, 27);
            DeleteAfter_checkBox.TabIndex = 1;
            DeleteAfter_checkBox.TextAlign = ContentAlignment.TopLeft;
            DeleteAfter_checkBox.UseVisualStyleBackColor = true;
            // 
            // DropZone
            // 
            DropZone.AllowDrop = true;
            DropZone.BorderStyle = BorderStyle.FixedSingle;
            DropZone.Location = new Point(10, 10);
            DropZone.Name = "DropZone";
            DropZone.Size = new Size(300, 252);
            DropZone.TabIndex = 0;
            DropZone.Text = "Drop files";
            DropZone.TextAlign = ContentAlignment.MiddleCenter;
            DropZone.DragDrop += DropZone_DragDrop;
            DropZone.DragEnter += DropZone_DragEnter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 307);
            label1.Name = "label1";
            label1.Size = new Size(227, 32);
            label1.TabIndex = 3;
            label1.Text = "Delete after convert";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 269);
            label2.Name = "label2";
            label2.Size = new Size(90, 32);
            label2.TabIndex = 4;
            label2.Text = "Quality";
            // 
            // QualityNumericUpDown
            // 
            QualityNumericUpDown.Location = new Point(217, 269);
            QualityNumericUpDown.Name = "QualityNumericUpDown";
            QualityNumericUpDown.Size = new Size(93, 39);
            QualityNumericUpDown.TabIndex = 5;
            QualityNumericUpDown.Value = new decimal(new int[] { 85, 0, 0, 0 });
            // 
            // ShowLogButton
            // 
            ShowLogButton.Location = new Point(12, 376);
            ShowLogButton.Name = "ShowLogButton";
            ShowLogButton.Size = new Size(298, 41);
            ShowLogButton.TabIndex = 6;
            ShowLogButton.Text = "Show Logs";
            ShowLogButton.TextAlign = ContentAlignment.TopCenter;
            ShowLogButton.UseVisualStyleBackColor = true;
            ShowLogButton.Click += ShowLogButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(340, 10);
            label3.Name = "label3";
            label3.Size = new Size(53, 32);
            label3.TabIndex = 7;
            label3.Text = "Log";
            // 
            // LogTextBox
            // 
            LogTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            LogTextBox.BackColor = SystemColors.Window;
            LogTextBox.Location = new Point(340, 45);
            LogTextBox.Multiline = true;
            LogTextBox.Name = "LogTextBox";
            LogTextBox.ReadOnly = true;
            LogTextBox.ScrollBars = ScrollBars.Both;
            LogTextBox.Size = new Size(622, 372);
            LogTextBox.TabIndex = 8;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 429);
            Controls.Add(LogTextBox);
            Controls.Add(label3);
            Controls.Add(ShowLogButton);
            Controls.Add(QualityNumericUpDown);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(DeleteAfter_checkBox);
            Controls.Add(DropZone);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            Text = "WebPConverter";
            TopMost = true;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)QualityNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private CheckBox DeleteAfter_checkBox;
        private Label DropZone;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private NumericUpDown QualityNumericUpDown;
        private Button ShowLogButton;
        private Label label3;
        private TextBox LogTextBox;
    }
}
