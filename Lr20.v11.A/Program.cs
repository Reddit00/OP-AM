using System;
using Microsoft.VisualBasic;
using System.Windows.Forms;
using System.IO;
class Program
{  // Програма для введення прізвищ письменників та збереження їх у файл
    static void Main(string[] args)
    {
        // Масив для збереження прізвищ письменників
        string[] writers = new string[5];
        // Введення прізвищ письменників
        for (int i = 0; i < writers.Length; i++)
        {
        repeatInput:
            writers[i] = Interaction.InputBox(
                "Введіть прізвище " + (i + 1).ToString() + "-го письменника",
                "Введення");
            // Перевірка на порожній рядок
            if (writers[i] == "")
            {
                if (MessageBox.Show("Порожній рядок! Повторити введення?", "Увага!",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
                {
                    goto repeatInput;
                }
                else return;
            }
        }
        // Шлях до файлу на робочому столі
        string desktopPath = @"D:\Nefodov.txt";
        // Запис прізвищ у файл
        File.WriteAllLines(desktopPath, writers);
        // Шлях до файлу на флешці (заміни букву диска на потрібну)
        string flashPath = @"L:\Nefodov.txt";
        // Копіювання файлу на флешку
        if (File.Exists(flashPath))
        // Видалення існуючого файлу
            File.Delete(flashPath);
        File.Copy(desktopPath, flashPath);

        // Повідомлення про успішне збереження
        MessageBox.Show("Дані про письменників збережено успішно!", "Результат",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
} 

