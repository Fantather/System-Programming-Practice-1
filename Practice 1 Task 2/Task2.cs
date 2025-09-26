using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practice_1_Task_2
{
    public partial class Task2 : Form
    {
        public Task2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void OpenCalculator_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void OpenNotepad_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void OpenPaint_Click(object sender, EventArgs e)
        {
            Process.Start("mspaint.exe");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Executable files (*.exe)|*.exe|All Files|*.*";

            if(ofd.ShowDialog() == DialogResult.OK)
            {
                try { Process.Start(ofd.FileName); }
                catch { MessageBox.Show("Вы выбрали не исполняемый (.exe) файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }
    }
}
