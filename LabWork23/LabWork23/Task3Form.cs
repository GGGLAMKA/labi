using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabWork23
{
    public partial class Task3Form : TemplateForm
    {
        private System.Windows.Forms.Timer timer;

        public Task3Form()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Задание 3";

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            labelDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
        
        private void Timer_Tick(object sender, EventArgs e)
        {
            labelDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}
