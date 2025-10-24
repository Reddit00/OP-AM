using System;
using System.IO;
struct Train
{
    public int number;              // Номер поїзда
    public string destination;      // Станція призначення
    public double departureTime;    // Час відправлення (години)
    public double travelTime;       // Час у дорозі (години)

    public void Input()
    {// Введення даних про поїзд
        Console.Write("Введіть номер поїзда: ");
        while (!int.TryParse(Console.ReadLine(), out number))
            Console.Write("Помилка! Введіть число: ");
        // Введення інших даних
        Console.Write("Введіть станцію призначення: ");
        destination = Console.ReadLine();
        // Введення часу відправлення та часу у дорозі
        Console.Write("Введіть час відправлення (години, наприклад 21.30): ");
        while (!double.TryParse(Console.ReadLine(), out departureTime))
            Console.Write("Помилка! Введіть число: ");
        Console.Write("Введіть час у дорозі (години): ");
        while (!double.TryParse(Console.ReadLine(), out travelTime))
            Console.Write("Помилка! Введіть число: ");
    }
// Запис даних про поїзд у файл
    public void WriteToFile(StreamWriter f)
    {
        f.WriteLine(number);
        f.WriteLine(destination);
        f.WriteLine(departureTime);
        f.WriteLine(travelTime);
    }
}
// Головний клас програми
class Program
{
    static void Main()
    {// Встановлення кодування консолі для коректного відображення українських символів
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Створення масиву для збереження даних про поїзди
        Train[] trains = new Train[3];   // вводимо 3 поїзди
        // Введення даних про поїзди
        Console.WriteLine("Введення даних про поїзди:");
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"\nПоїзд №{i + 1}");
            trains[i].Input();
        }
        // Запис даних про поїзди у файл
        using (StreamWriter f = new StreamWriter("D:\\Rozklad.txt"))
        {
            foreach (Train t in trains)
                t.WriteToFile(f);
        }

        Console.WriteLine("\nДані успішно записано у файл Rozklad.txt");
        Console.ReadLine();
    }
}
