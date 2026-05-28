using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace prakt12_Evsyukov_WF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button_Skobki_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите выражение", "Ошибка");
                return;
            }
            using (StreamWriter sw = File.CreateText("t.txt"))
            {
                sw.WriteLine(textBox1.Text);
            }
            label_message1.Text = "Выражение сохранено в t.txt";
        }

        private void button_Write_Click(object sender, EventArgs e)
        {
            string str = "";
            if (!File.Exists("t.txt"))
            {
                MessageBox.Show("Файл t.txt не найден", "Ошибка");
                return;
            }

            using (StreamReader sr = File.OpenText("t.txt"))
            {
                str = sr.ReadLine();
            }

            if (string.IsNullOrEmpty(str))
            {
                MessageBox.Show("Файл пуст!", "Ошибка");
                return;
            }
            ProcessExpression(str);
        }

        private void ProcessExpression(string expr)
        {
            label_message1.Text = "";
            label_message2.Text = "";
            Stack<int> openBrackets = new Stack<int>();
            bool[] keepChar = new bool[expr.Length];
            for (int i = 0; i < expr.Length; i++)
            {
                keepChar[i] = true;
            }
            for (int i = 0; i < expr.Length; i++)
            {
                if (expr[i] == '(')
                {
                    openBrackets.Push(i);
                }
                else if (expr[i] == ')')
                {
                    if (openBrackets.Count > 0)
                    {
                        openBrackets.Pop();
                    }
                    else
                    {
                        keepChar[i] = false;
                    }
                }
            }
            bool hasExtraClose = false;
            for (int i = 0; i < keepChar.Length; i++)
            {
                if (keepChar[i] == false)
                {
                    hasExtraClose = true;
                }
            }
            if (openBrackets.Count == 0 && !hasExtraClose)
            {
                label_message1.Text = "Скобки сбалансированы";
            }
            else
            {
                string errorText = "";
                foreach (int index in openBrackets)
                {
                    errorText += $"Возможно лишняя ( скобка в позиции: {index + 1}\n";
                }
                for (int i = 0; i < keepChar.Length; i++)
                {
                    if (keepChar[i] == false)
                    {
                        errorText += $"Лишняя ) скобка в позиции: {i + 1}\n";
                    }
                }
                label_message1.Text = "Дисбаланс скобок!";
                label_message2.Text = errorText;
            }
            string fixedExpr = "";
            for (int i = 0; i < expr.Length; i++)
            {
                if (keepChar[i] == true)
                {
                    fixedExpr += expr[i];
                }
            }
            int missingCloseCount = openBrackets.Count;
            for (int i = 0; i < missingCloseCount; i++)
            {
                fixedExpr += ")";
            }
            File.WriteAllText("t1.txt", fixedExpr);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
