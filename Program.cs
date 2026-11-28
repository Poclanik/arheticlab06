// Console.WriteLine("Программа запущена");
// Console.ReadKey();

// Console.WriteLine("Программа запущена.");
// Console.WriteLine("Найдите этот процесс в Мониторинге системы.");
// Console.ReadKey();

// using System.Diagnostics;

// Process currentProcess = Process.GetCurrentProcess();

// Console.WriteLine($"PID: {currentProcess.Id}");

// Console.WriteLine(
//     $"Память процесса: {currentProcess.WorkingSet64 / 1024.0 / 1024.0:F2} МБ"
// );

// Console.WriteLine("Нажмите Enter для завершения.");

// Console.ReadLine();

using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Process currentProcess = Process.GetCurrentProcess();

        Console.WriteLine("=== Практическая работа №6 ===");
        Console.WriteLine($"Название процесса: {currentProcess.ProcessName}");
        Console.WriteLine($"PID: {currentProcess.Id}");

        Console.WriteLine(
            $"Память процесса: {currentProcess.WorkingSet64 / 1024.0 / 1024.0:F2} МБ"
        );

        Console.WriteLine();
        Console.WriteLine("Начинаем вычисления...");

        long result = 0;
        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < 10)
        {
            for (int i = 0; i < 1_000_000; i++)
            {
                result += (long)i * i;
            }
        }

        timer.Stop();
        currentProcess.Refresh();

        Console.WriteLine();
        Console.WriteLine("=== Результаты ===");
        Console.WriteLine($"PID: {currentProcess.Id}");

        Console.WriteLine(
            $"Использование памяти: {currentProcess.WorkingSet64 / 1024.0 / 1024.0:F2} МБ"
        );

        Console.WriteLine($"Результат вычислений: {result}");
        Console.WriteLine($"Время вычислений: {timer.ElapsedMilliseconds} мс");

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для завершения программы.");

        Console.ReadLine();
    }
}