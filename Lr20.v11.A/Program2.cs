using System;
using System.Windows.Forms;
using System.IO;
class Program
{   // Програма для зчитування прізвищ письменників з файлу
    static void Main(string[] args)
    {
        string[] writers;
        // Перевірка наявності файлу з даними письменників
        if (!File.Exists("D:\\Nefodov.txt"))
        {
            MessageBox.Show("Файл з даними письменників відсутній.\n\nЗчитування виконати неможливо.",
                "Увага!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
        }
        // Зчитування прізвищ письменників з файлу
        writers = File.ReadAllLines("D:\\Nefodov.txt");
        // Формування рядка для виведення
        string res = "";
        for (int i = 0; i < writers.Length; i++)
            res += (i + 1).ToString() + ". " + writers[i] + "\n";
        // Виведення прізвищ письменників
        MessageBox.Show("Перелік письменників:\n" + res,
            "Результати", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

