using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
class Program
{   // Програма для обчислення значення за формулою

    // введення дійсного числа з перевіркою
    static bool InputDouble(ref double x, string msg)
    {
        string s = x.ToString();
    Povtor:
        s = Interaction.InputBox(msg, "Введення", s);
        try
        {
            x = Convert.ToDouble(s);
        }
        catch
        {
            if (MessageBox.Show("Ви ввели не число.\nБажаєте повторити?", "Помилка",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                goto Povtor;
            else
                return false;
        }
        return true;
    }
    // обчислення значення за формулою
    static double Calculate(double x, double y, double z)
    {
        double s = Math.Log(Math.Abs(x - y)) / 76.0
                 - (3 * z * x) / Math.Log(Math.Abs(1.3 - x * y))
                 + Math.Log(Math.Abs(y - 1.3 * z)) / 98.0;
        return s;
    }
    static void Main()
    {
        double x = 1.5, y = 0.1, z = 0.5;
    Povtor:
        if (!InputDouble(ref x, "Введіть x:")) return;
        if (!InputDouble(ref y, "Введіть y:")) return;
        if (!InputDouble(ref z, "Введіть z:")) return;

        double S = Calculate(x, y, z);
        
        if (MessageBox.Show(
            $"При x={x}, y={y}, z={z}\nS = {S}",
            "Результат обчислень",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information) == DialogResult.Yes)
            goto Povtor;
    }
}
