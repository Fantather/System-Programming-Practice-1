using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TimersTimer = System.Timers.Timer;

// Завдання 1
// Розробіть додаток, який відображає список процесів
// Користувач може вказати часовий інтервал для оновлення списку
// Обов'язково створіть віконний інтерфейс додатка

// Завдання 2
// Додайте до першого завдання можливість вибору конкретного процесу в списку
// При виборі процесу відображається детальна інформація про нього
//
// Наприклад:
// Ідентифікатор процесу
// Час старту
// Загальна кількість процесорного часу, витраченого на цей процес
// Кількість потоків
// Кількість копій процесу такого виду (якщо у вас запущено п'ять блокнотів, має з'явитися число п'ять)

// Завдання 3
// Додайте до другого завдання можливість завершення обраного процесу

// Завдання 4
// Розробіть додаток, який надає користувачеві можливість запуску інших додатків
//
// Користувач може запустити:
// Блокнот
// Калькулятор
// Paint
// Свій власний інший додаток


namespace Practice_1.Process_Manager
{
    internal class ProcessManager : IDisposable
    {
        private readonly TimersTimer _timer;
        public List<Process> ProcessList;

        public ProcessManager()
        {
            _timer = new(5000);
            _timer.Start();
            _timer.Elapsed += OnTimerElapsed;
            ProcessList = [.. Process.GetProcesses()];
        }

        public bool SetPeriod(int period)
        {
            if(period >= 1000)
            {
                _timer.Interval = period;
                return true;
            }

            else return false;
        }

        public event EventHandler? TimerWorked;

        private void OnTimerElapsed(object? sender, EventArgs e)
        {
            ProcessList = [.. Process.GetProcesses()];
            TimerWorked?.Invoke(this, e);
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
