using System;
using System.IO;
using System.Linq;
// Структура для збереження даних про поїзд
struct Train
{ 
    public int number; // Номер поїзда
    public string destination; // Станція призначення
    public double departureTime; // Час відправлення (години)
    public double travelTime; // Час у дорозі (години)
// Введення даних про поїзд
    public void ReadFromFile(StreamReader f)
    {
        number = int.Parse(f.ReadLine());
        destination = f.ReadLine();
        departureTime = double.Parse(f.ReadLine());
        travelTime = double.Parse(f.ReadLine());
    }
    // Виведення інформації про поїзд
    public void Info()
    {
        Console.WriteLine($"Поїзд №{number}, станція: {destination}, " +
                          $"відправлення: {departureTime} год, у дорозі: {travelTime} год");
    }
}
// Головний клас програми
class Program
{
    static void Main()
    { 
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Перевірка наявності файлу з розкладом поїздів
        if (!File.Exists("D:\\Rozklad.txt"))
        {
            Console.WriteLine("Файл Rozklad.txt відсутній. Зчитування неможливе.");
            Console.ReadLine();
            return;
        }
        // Зчитування даних про поїзди з файлу
        Train[] trains;
        using (StreamReader f1 = new StreamReader("D:\\Rozklad.txt"))
        {
            int count = File.ReadAllLines("D:\\Rozklad.txt").Length / 4;
            trains = new Train[count];
            for (int i = 0; i < count; i++)
                trains[i].ReadFromFile(f1);
        }
        // Виведення інформації про всі поїзди
        Console.WriteLine("Усі поїзди:");
        foreach (Train t in trains) t.Info();
        // Фільтрація поїздів, що відправляються у ковельському напрямі між 20 і 24 год
        Console.WriteLine("\nПоїзди, що відправляються у ковельському напрямі між 20 і 24 год:");
        var kovelTrains = trains
            .Where(t => t.destination.ToLower().Contains("ковель") && t.departureTime >= 20 && t.departureTime <= 24);
        // Виведення інформації про відфільтровані поїзди
        foreach (Train t in kovelTrains)
            t.Info();
        Console.ReadLine();
    }
}
