using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            settingWindows();
        }

        private void settingWindows()
        {
            this.CenterToScreen();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int X))
            {
                return;
            }
            if (X < 4 || X > 1500)
            {
                return;
            }
            findX(X);
        }
        public void findX(int X)
        {
            string result = "";
            int count = 0;
            for (int A = 1; A <= X / 4; A++)
            {
                for(int B = A; B <= (X - A) / 3; B++)
                {
                    for(int C = B; C <= (X - A - B) / 2; C++)
                    {
                        int D = X - A - B - C;
                        if (D >= C)
                        {
                            //result = $"{X} = {A} + {B} + {C} + {D}";
                            count++;
                        }
                    }
                }
            }
            result = $"Всего найдено:{count}";
            Console.WriteLine(result.ToString());
            // 10 = 1+1+1+7 1
            // 10 = 1+1+2+6 2
            // 10 = 1+1+3+5 3
            // 10 = 1+1+4+4 4
            // 10 = 1+2+2+5 5
            // 10 = 1+2+3+4 6
            // 10 = 1+3+3+3 7
            // 10 = 2+2+2+4 8
            // 10 = 2+2+3+3 9
        }
    }
}
// задано число Х (4<=X<=1500).
// Найти способы предстваить его в виде суммы четрырех натуральных чилес: X=A+B+C+D, A<=B<=C<=D