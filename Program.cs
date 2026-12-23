﻿using System.Diagnostics;

const int size = 50_000_000;
int[] data = new int[size];
for (int i = 0; i < data.Length; i++)
{
    data[i] = i;
}

Console.WriteLine("=== Шаги 3 и 4. Один проход (разное число элементов) ===");
RunSimple("Последовательный доступ (шаг 1)", data, 1, 1);
RunSimple("Доступ через большой шаг (шаг 16)", data, 16, 1);

Console.WriteLine("\n=== Шаг 5. 5 повторов (разное число обращений) ===");
RunSimple("Последовательный доступ (5 повторов)", data, 1, 5);
RunSimple("Шаг 16 (5 повторов)", data, 16, 5);

Console.WriteLine("\n=== Шаги 6 и 8. Честный эксперимент (одинаковые 50 000 000 обращений) ===");
const int accesses = 50_000_000;
int[] steps = { 1, 2, 4, 8, 16, 32, 64 };

foreach (int step in steps)
{
    RunFairTest($"Шаг {step}", data, step, accesses);
}

static void RunSimple(string name, int[] data, int step, int repetitions)
{
    long sum = 0;
    Stopwatch timer = Stopwatch.StartNew();
    for (int r = 0; r < repetitions; r++)
    {
        for (int i = 0; i < data.Length; i += step)
        {
            sum += data[i];
        }
    }
    timer.Stop();
    Console.WriteLine($"{name}: {timer.ElapsedMilliseconds} мс (Сумма: {sum})");
}

static void RunFairTest(string name, int[] data, int step, int accesses)
{
    long sum = 0;
    Stopwatch timer = Stopwatch.StartNew();
    int index = 0;
    for (int i = 0; i < accesses; i++)
    {
        sum += data[index];
        index += step;
        if (index >= data.Length)
        {
            index -= data.Length;
        }
    }
    timer.Stop();
    Console.WriteLine($"{name}: {timer.ElapsedMilliseconds} мс (Сумма: {sum})");
}