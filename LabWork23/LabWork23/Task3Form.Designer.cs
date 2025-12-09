namespace LabWork23
{
    partial class Task3Form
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
            labelDate = new Label();
            SuspendLayout();
            // 
            // labelDate
            // 
            labelDate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelDate.AutoSize = true;
            labelDate.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelDate.Location = new Point(176, 170);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(85, 18);
            labelDate.TabIndex = 1;
            labelDate.Text = "labelDate";
            // 
            // Task3Form
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(438, 450);
            Controls.Add(labelDate);
            Name = "Task3Form";
            Text = "Задание 3";
            TransparencyKey = Color.White;
            Load += Form1_Load;
            Controls.SetChildIndex(labelDate, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate;
    }
}