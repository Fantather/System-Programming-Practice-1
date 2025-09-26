using Practice_1.Process_Manager;
using System.Diagnostics;
using System.Windows.Forms;

namespace Practice_1
{
    public partial class Form1 : Form
    {
        private ProcessManager _processManager;
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _processManager = new ProcessManager();

            _processManager.TimerWorked += OnTimerWorked;
            UpdateProcessListBox();
        }


        // Обработчик таймера
        private void OnTimerWorked(object? sender, EventArgs e)
        {
            UpdateProcessListBox();
        }

        // Обработчик при изменении времени обновления списка процессов
        private void ChangeProcessTimeUpdate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(ProcessTimeUpdate.Text, out int period))
            {
                period *= 1000;
                if (_processManager.SetPeriod(period) == false)
                {
                    CallExceptionMessageBox("Интервал не может быть меньше одной секунды");
                }
                ProcessTimeUpdate.Text = "";
            }

            else CallExceptionMessageBox("Ожидается целочисленное число");
        }

        // Обработчик выбора другого элемента в списке процессов
        private void ProcessListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProcessDetailsListBox();
        }

        // Обработчик кнопки, которая пытается завершить процесс
        private void EndProcess_Click(object sender, EventArgs e)
        {
            Process? proc = (Process?)ProcessListBox.SelectedItem;
            if (proc != null)
            {
                try
                {
                    proc.Kill();
                    proc.WaitForExit(); // ждём завершения процесса
                    MessageBox.Show($"Процесс {proc.ProcessName} (Id: {proc.Id}) завершён");
                    UpdateProcessListBox();
                }

                catch (Exception ex)
                {
                    CallExceptionMessageBox($"Не удалось завершить процесс: {ex.Message}");
                }
            }
        }


        /* === Вспомогательные методы === */

        // Обновление списка активных процессов
        private void UpdateProcessListBox()
        {
            ProcessListBox.Items.Clear();

            if (_processManager.ProcessList != null)
            {
                foreach (var proc in _processManager.ProcessList)
                {
                    ProcessListBox.Items.Add(proc);
                }

                ProcessListBox.DisplayMember = "ProcessName";
            }
        }

        // Обновление списка информации о процессе
        private void UpdateProcessDetailsListBox()
        {
            ProcessDetailsListBox.Items.Clear();

            if (_processManager.ProcessList != null)
            {
                Process? proc = (Process?)ProcessListBox.SelectedItem;
                if (proc != null)
                {
                    int copies = Process.GetProcessesByName(proc.ProcessName).Length;

                    ProcessDetailsListBox.Items.Add($"Id процесса: {proc.Id}");
                    ProcessDetailsListBox.Items.Add($"Количество потоков: {proc.Threads.Count}");
                    ProcessDetailsListBox.Items.Add($"Сколько подобных процессов запущено: {copies}");

                    try { ProcessDetailsListBox.Items.Add($"Время начала процесса: {proc.StartTime}"); }
                    catch { ProcessDetailsListBox.Items.Add($"Время начала процесса: Эта информация недоступна"); }

                    try { ProcessDetailsListBox.Items.Add($"Сколько времени работает процесс: {proc.TotalProcessorTime:hh\\:mm\\:ss}"); }
                    catch { ProcessDetailsListBox.Items.Add($"Сколько времени работает процесс: Эта информация недоступна"); }
                }
            }
        }

        // Вывод сообщения об ошибке
        private void CallExceptionMessageBox(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        
    }
}
