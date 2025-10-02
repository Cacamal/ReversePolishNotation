using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Figurki;

namespace OAIP_Figures
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Init.bitmap = new Bitmap(pictureBox1.ClientSize.Width, pictureBox1.ClientSize.Height);
            Init.pen = new Pen(Color.Black, 3);
            Init.pictureBox = pictureBox1;
        }

        static class RPN
        {
            public static bool CalculateRPN(string expression)
            {
                string numbers = "";
                string words = "";
                bool flag = false;
                Stack<object> stack = new();
                for (int i = 0; i < expression.Length; i++)
                {
                    char c = expression[i];
                    if (char.IsDigit(c))
                    {
                        numbers += c;
                    }
                    else if (c == '-' && string.IsNullOrEmpty(numbers))
                    {
                        numbers += c;
                    }
                    else if (IsOperator(c) && i == expression.Length - 1)
                    {
                        flag = true;
                        if (!ApplyOperation(stack, c))
                        {
                            return false;
                        }
                    }
                    else if (char.IsLetter(c))
                    {
                        words += c;
                    }
                    else if (expression.Contains(',') || expression.Contains('.'))
                    {
                        MessageBox.Show("Можно вписывать только целые числа");
                        return false;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(numbers))
                        {
                            stack.Push(int.Parse(numbers));
                            numbers = "";
                        }
                        else if (!string.IsNullOrEmpty(words))
                        {
                            stack.Push(words);
                            words = "";
                        }
                    }
                }
                if (flag == false)
                {
                    return false;
                }
                return true;
            }

            private static bool IsOperator(char c)
            {
                if (c == 'E' || c == 'M' || c == 'D')
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            private static bool ApplyOperation(Stack<object> operands, char c)
            {
                if (c == 'E' && operands.Count == 5)
                {
                    int y = (int)operands.Pop();
                    int x = (int)operands.Pop();
                    int w = (int)operands.Pop();
                    int h = (int)operands.Pop();

                    object nameObj = operands.Pop();
                    if (!(nameObj is string name))
                    {
                        MessageBox.Show("На место имени введите текст!");
                        return false;
                    }
                    if (w == h)
                    {
                        MessageBox.Show("Эллипс не является кргом!");
                        return false;
                    }
                    else if (x + w > Init.pictureBox.Width || h + y > Init.pictureBox.Height || Init.pictureBox.Width - w < x || Init.pictureBox.Height - h < y)
                    {
                        MessageBox.Show("Эллипс выходит за границу");
                        return false;
                    }
                    else if (w <= 0 || h <= 0)
                    {
                        MessageBox.Show("Ширина и высота не могут быть отрицательными или равными нулю");
                        return false;
                    }
                    else if (x < 0 || y < 0)
                    {
                        MessageBox.Show("Координаты не могут быть отрицательными");
                        return false;
                    }
                    else if (x > 1000 || y > 1000 || w > 1000 || h > 1000)
                    {
                        MessageBox.Show("Вы передали слишком большое значение");
                        return false;
                    }
                    
                    else
                    {
                        foreach (Figure fig in ShapeContainer.figureList)
                        {
                            if (fig.name == name)
                            {
                                MessageBox.Show("Введите уникальное имя для фигуры!");
                                return false;
                            }
                        }
                        Ellipse ellipse = new Ellipse(x, y, w, h, name);
                        ellipse.Draw();
                        ShapeContainer.AddFigure(ellipse);
                    }
                }
                else if (operands.Count != 5)
                {
                    MessageBox.Show("Вы передали неверное количество значений");
                    return false;
                }

                else if (c == 'M' && operands.Count == 3)
                {
                    string name = (string)operands.Pop();
                    int x = (int)operands.Pop();
                    int y = (int)operands.Pop();
                    bool flag = false;
                    foreach (Figure figMove in ShapeContainer.figureList)
                    {
                        if (figMove.name == name)
                        {
                            flag = true;
                        }
                    }
                    if (flag == false)
                    {
                        MessageBox.Show("Нет фигуры с таким именем");
                        return false;
                    }
                    Ellipse fig = (Ellipse)ShapeContainer.figureList.Find(figure => figure.name == name);
                    if (fig != null)
                    {
                        if (!fig.MoveTo(x, y))
                        {
                            return false;
                        }
                    }
                }
                else if (c == 'D' && operands.Count == 1)
                {
                    string name = (string)operands.Pop();

                    bool flag = false;
                    foreach (Figure figMove in ShapeContainer.figureList)
                    {
                        if (figMove.name == name)
                        {
                            flag = true;
                        }
                    }
                    if (flag == false)
                    {
                        MessageBox.Show("Нет фигуры с таким именем");
                        return false;
                    }
                    Ellipse fig = (Ellipse)ShapeContainer.figureList.Find(figure => figure.name == name);
                    if (fig != null)
                    {
                        fig.DeleteF(fig);
                    }
                }
                else { 
                    return false; 
                }
                return true;
            }
        }

        private void textBoxCommand_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string a = textBoxCommand.Text;
                    if (RPN.CalculateRPN(a))
                    {
                        History.Items.Add($"Выполнено {a}");
                    }
                    else
                    {
                        History.Items.Add("Ошибка");
                    }
                }
                catch
                {
                    History.Items.Add("Ошибка");
                }
                textBoxCommand.Text = "";
            }
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            textBoxCommand.Text = "name;h;w;x;y;E";
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            textBoxCommand.Text = "name;D";
        }

        private void buttonMoveTo_Click(object sender, EventArgs e)
        {
            textBoxCommand.Text = "dy;dx;name;M";
        }
    }
}
