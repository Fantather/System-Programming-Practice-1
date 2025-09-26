namespace Practice_1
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
            ProcessListBox = new ListBox();
            ProcessTimeUpdate = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ChangeProcessTimeUpdate = new Button();
            ProcessDetailsListBox = new ListBox();
            label3 = new Label();
            EndProcess = new Button();
            SuspendLayout();
            // 
            // ProcessListBox
            // 
            ProcessListBox.FormattingEnabled = true;
            ProcessListBox.HorizontalScrollbar = true;
            ProcessListBox.Location = new Point(21, 40);
            ProcessListBox.Name = "ProcessListBox";
            ProcessListBox.Size = new Size(245, 454);
            ProcessListBox.TabIndex = 0;
            ProcessListBox.SelectedIndexChanged += ProcessListBox_SelectedIndexChanged;
            // 
            // ProcessTimeUpdate
            // 
            ProcessTimeUpdate.Location = new Point(681, 230);
            ProcessTimeUpdate.Name = "ProcessTimeUpdate";
            ProcessTimeUpdate.Size = new Size(112, 23);
            ProcessTimeUpdate.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 22);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 2;
            label1.Text = "Список процессов";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(681, 188);
            label2.Name = "label2";
            label2.Size = new Size(112, 30);
            label2.TabIndex = 3;
            label2.Text = "Время обновления\r\n   процессов (Сек)";
            // 
            // ChangeProcessTimeUpdate
            // 
            ChangeProcessTimeUpdate.Location = new Point(695, 259);
            ChangeProcessTimeUpdate.Name = "ChangeProcessTimeUpdate";
            ChangeProcessTimeUpdate.Size = new Size(84, 23);
            ChangeProcessTimeUpdate.TabIndex = 4;
            ChangeProcessTimeUpdate.Text = "Применить";
            ChangeProcessTimeUpdate.UseVisualStyleBackColor = true;
            ChangeProcessTimeUpdate.Click += ChangeProcessTimeUpdate_Click;
            // 
            // ProcessDetailsListBox
            // 
            ProcessDetailsListBox.FormattingEnabled = true;
            ProcessDetailsListBox.HorizontalScrollbar = true;
            ProcessDetailsListBox.Location = new Point(290, 40);
            ProcessDetailsListBox.Name = "ProcessDetailsListBox";
            ProcessDetailsListBox.Size = new Size(359, 454);
            ProcessDetailsListBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(411, 22);
            label3.Name = "label3";
            label3.Size = new Size(101, 15);
            label3.TabIndex = 6;
            label3.Text = "Детали процесса";
            // 
            // EndProcess
            // 
            EndProcess.Location = new Point(681, 439);
            EndProcess.Name = "EndProcess";
            EndProcess.Size = new Size(116, 55);
            EndProcess.TabIndex = 7;
            EndProcess.Text = "Завершить выбранный процесс";
            EndProcess.UseVisualStyleBackColor = true;
            EndProcess.Click += EndProcess_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 516);
            Controls.Add(EndProcess);
            Controls.Add(label3);
            Controls.Add(ProcessDetailsListBox);
            Controls.Add(ChangeProcessTimeUpdate);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(ProcessTimeUpdate);
            Controls.Add(ProcessListBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox ProcessListBox;
        private TextBox ProcessTimeUpdate;
        private Label label1;
        private Label label2;
        private Button ChangeProcessTimeUpdate;
        private ListBox ProcessDetailsListBox;
        private Label label3;
        private Button EndProcess;
    }
}
