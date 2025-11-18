using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Bai06
{
    public partial class Form1 : Form
    {
        Double resultValue = 0;

        String operationPerformed = "";

        bool isOperationPerformed = false;

        Double memoryValue = 0;

        bool isResultShown = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void NumBtn_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if ((textBox1.Text == "0") || (isOperationPerformed) || (isResultShown))
            {
                textBox1.Clear();
            }
            isOperationPerformed = false;
            isResultShown = false; 

            if (button.Text == ".")
            {
                if (textBox1.Text == "") textBox1.Text = "0.";
                else if (!textBox1.Text.Contains(".")) textBox1.Text = textBox1.Text + ".";
            }
            else
            {
                textBox1.Text = textBox1.Text + button.Text;
            }
        }

        private void operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (resultValue != 0)
            {
                if (!isOperationPerformed) 
                {
                    btnEqual.PerformClick();
                }

                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                resultValue = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                isOperationPerformed = true;
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            resultValue = 0;
            operationPerformed = "";
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            Double secondNum = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);

            switch (operationPerformed)
            {
                case "+":
                    textBox1.Text = (resultValue + secondNum).ToString(CultureInfo.InvariantCulture);
                    break;
                case "-":
                    textBox1.Text = (resultValue - secondNum).ToString(CultureInfo.InvariantCulture);
                    break;
                case "*":
                    textBox1.Text = (resultValue * secondNum).ToString(CultureInfo.InvariantCulture);
                    break;
                case "/":
                    if (secondNum == 0)
                    {
                        textBox1.Text = "Mẫu số không thể bằng 0";
                        return;
                    }
                    else textBox1.Text = (resultValue / secondNum).ToString(CultureInfo.InvariantCulture);
                    break;
                case "%":
                    if (secondNum == 0)
                    {
                        textBox1.Text = "Lỗi";
                        return;
                    }
                    textBox1.Text = (resultValue % secondNum).ToString(CultureInfo.InvariantCulture);
                    break;
                default:
                    break;
            }
            double checkVal;
            if (Double.TryParse(textBox1.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out checkVal))
            {
                if (Double.IsInfinity(checkVal) || Double.IsNaN(checkVal))
                {
                    textBox1.Text = "Lỗi";
                    resultValue = 0;
                }
                else
                {
                    resultValue = checkVal;
                }
            }

            operationPerformed = "";
            isResultShown = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double value = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Text = Math.Sqrt(value).ToString(CultureInfo.InvariantCulture);
        }

        private void btnNghichDao_Click(object sender, EventArgs e)
        {
            double value = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Text = (1.0 / value).ToString(CultureInfo.InvariantCulture);
        }

        private void btnDoiDau_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") return;

            double value = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Text = (-value).ToString(CultureInfo.InvariantCulture);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
            }
            if (textBox1.Text == "")
            {
                textBox1.Text = "0";
            }
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memoryValue = 0; 
            MessageBox.Show("Memory Cleared");
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            textBox1.Text = memoryValue.ToString(CultureInfo.InvariantCulture);
        }

        private void btnMS_Click(object sender, EventArgs e)
        {
            memoryValue = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
        }

        private void btnMplus_Click(object sender, EventArgs e)
        {
            memoryValue += Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
        }
    }
}
