namespace LabWork23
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
            buttonTask2 = new Button();
            buttonTask3 = new Button();
            buttonTask4 = new Button();
            SuspendLayout();
            // 
            // buttonTask2
            // 
            buttonTask2.Location = new Point(72, 65);
            buttonTask2.Name = "buttonTask2";
            buttonTask2.Size = new Size(87, 37);
            buttonTask2.TabIndex = 0;
            buttonTask2.Text = "Задание 2";
            buttonTask2.UseVisualStyleBackColor = true;
            buttonTask2.Click += buttonTask2_Click;
            // 
            // buttonTask3
            // 
            buttonTask3.Location = new Point(72, 123);
            buttonTask3.Name = "buttonTask3";
            buttonTask3.Size = new Size(87, 37);
            buttonTask3.TabIndex = 1;
            buttonTask3.Text = "Задание 3";
            buttonTask3.UseVisualStyleBackColor = true;
            buttonTask3.Click += buttonTask3_Click;
            // 
            // buttonTask4
            // 
            buttonTask4.Location = new Point(72, 179);
            buttonTask4.Name = "buttonTask4";
            buttonTask4.Size = new Size(87, 37);
            buttonTask4.TabIndex = 2;
            buttonTask4.Text = "Задание 4";
            buttonTask4.UseVisualStyleBackColor = true;
            buttonTask4.Click += buttonTask4_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(234, 311);
            Controls.Add(buttonTask4);
            Controls.Add(buttonTask3);
            Controls.Add(buttonTask2);
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Главная форма";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button buttonTask2;
        private Button buttonTask3;
        private Button buttonTask4;
    }
}
