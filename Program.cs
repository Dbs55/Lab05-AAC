// using System.Diagnostics;

// const int size = 50_000_000;
// int[] data = new int[size];

// for (int i = 0; i < data.Length; i++)
// {
//     data[i] = i;
// }

// long sum = 0;
// Stopwatch timer = Stopwatch.StartNew();

// for (int i = 0; i < data.Length; i += 16)
// {
//     sum += data[i];
// }

// timer.Stop();

// Console.WriteLine($"Результат: {sum}");
// Console.WriteLine($"Время: {timer.ElapsedMilliseconds} мс");
// using System.Diagnostics;

// const int size = 50_000_000;
// const int repetitions = 5;
// int[] data = new int[size];

// for (int i = 0; i < data.Length; i++)
// {
//     data[i] = i;
// }

// long sum = 0;
// Stopwatch timer = Stopwatch.StartNew();

// for (int r = 0; r < repetitions; r++)
// {
//     for (int i = 0; i < data.Length; i+=16)
//     {
//         sum += data[i];
//     }
// }

// timer.Stop();

// Console.WriteLine("Последовательный доступ");
// Console.WriteLine($"Результат: {sum}");
// Console.WriteLine($"Время: {timer.ElapsedMilliseconds} мс");