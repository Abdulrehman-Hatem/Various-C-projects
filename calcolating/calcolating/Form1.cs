using System.CodeDom.Compiler;
using NCalc;

namespace calcolating
{


    public partial class Sloppy_calc : Form
    {
        static long Factorial(int n)
        {
            if (n <= 1)
                return 1;
            return n * Factorial(n - 1);
        }

        float num1, num2;
        char ops;
        Boolean rad = false;

        public Sloppy_calc()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 270;
            textBox1.Width = 230;

        }
        private void standardToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Width = 270;
            textBox1.Width = 230;
        }

        private void scientificToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 459;
            textBox1.Width = 417;
        }
        private void graphingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 763;
            textBox1.Width = 417;
        }

        private void button_click(object sender, EventArgs e)
        {
            if ((sender as Button).Text == ".")
            {

                if (!textBox1.Text.Contains("."))
                    textBox1.Text = textBox1.Text + (sender as Button).Text;
            }
            else
            {
                textBox1.Text = textBox1.Text + (sender as Button).Text;
            }
        }

        private void operation(object op, EventArgs arg)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == ".")
            {
                num1 = 0;
            }
            else
            {
                num1 = float.Parse(textBox1.Text);
            }
            textBox1.Clear();
            ops = char.Parse((op as Button).Text);

        }

        private void equal(object eq, EventArgs eqs)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == ".")
            {
                num2 = 0;
            }
            else
            {
                num2 = float.Parse(textBox1.Text);
                textBox1.Clear();
            }
            switch (ops)
            {
                case '+': num2 = num1 + num2; break;
                case '-': num2 = num1 - num2; break;
                case 'X': num2 = num1 * num2; break;
                case '/': num2 = num1 / num2; break;
            }
            ops = ' ';
            textBox1.Text = num2.ToString();

        }

        private void rst(object rst, EventArgs rsst)
        {
            textBox1.Clear();
            ops = ' ';
            num1 = float.NaN;
            num2 = float.NaN;
        }

        private void clear(object rst, EventArgs rsst)
        {
            textBox1.Clear();
        }

        private void backspace(object send, EventArgs arg)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
            }
        }


        private void Pie_Click(object sender, EventArgs e)
        {
            textBox1.Text = "3.14159265359";
        }

        private void ee_Click(object sender, EventArgs e)
        {
            textBox1.Text = "2.71828182846";
        }

        private void log_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double logd = double.Parse(textBox1.Text);
                logd = Math.Log10(logd);
                textBox1.Text = logd.ToString();
            }
        }

        private void ln_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double ln = double.Parse(textBox1.Text);
                ln = Math.Log(ln);
                textBox1.Text = ln.ToString();
            }
        }

        private void pow2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double pow = double.Parse(textBox1.Text);
                pow = Math.Pow(pow, 2);
                textBox1.Text = pow.ToString();
            }

        }

        private void pow3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double pow = double.Parse(textBox1.Text);
                pow = Math.Pow(pow, 3);
                textBox1.Text = pow.ToString();
            }
        }

        private void root_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double root = double.Parse(textBox1.Text);
                root = Math.Sqrt(root);
                textBox1.Text = root.ToString();
            }
        }

        private void sin_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                if (rad = false)
                {
                    thing = thing * (Math.PI / 180);
                }
                thing = Math.Sin(thing);
                textBox1.Text = thing.ToString();
            }
        }

        private void cos_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                if (rad = false)
                {
                    thing = thing * (Math.PI / 180);
                }
                thing = Math.Cos(thing);
                textBox1.Text = thing.ToString();
            }
        }

        private void tan_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                if (rad = false)
                {
                    thing = thing * (Math.PI / 180);
                }
                thing = Math.Tan(thing);
                textBox1.Text = thing.ToString();
            }
        }

        private void sinh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                if (rad = false)
                {
                    thing = thing * (Math.PI / 180);
                }
                thing = Math.Sinh(thing);
                textBox1.Text = thing.ToString();
            }
        }

        private void cosh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                if (rad = false)
                {
                    thing = thing * (Math.PI / 180);
                }
                thing = Math.Cosh(thing);
                textBox1.Text = thing.ToString();
            }
        }

        private void tanh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                if (rad = false)
                {
                    thing = thing * (Math.PI / 180);
                }
                thing = Math.Tanh(thing);
                textBox1.Text = thing.ToString();
            }
        }

        private void omg_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {

                double n = double.Parse(textBox1.Text);
                if (n % 1 == 0&&n>0)
                {
                    int n1 = (int)n;
                    long n2 = Factorial(n1);

                    textBox1.Text = n2.ToString();
                }
            }
        }

        private void exp_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                double thing = double.Parse(textBox1.Text);
                thing = Math.Exp(thing);
                textBox1.Text = thing.ToString();
            }

        }

        private void degToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rad = false;
        }

        private void radToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rad = true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int width = panel1.Width;
            int height = panel1.Height;

            int centerX = width / 2;
            int centerY = height / 2;

            Pen pen1 = new Pen(Color.Black, 3);
            g.DrawLine(pen1, centerX, 0, centerX, height);
            g.DrawLine(pen1, 0, centerY, width, centerY);

           
            string rawInput = textBox2.Text;
            if (string.IsNullOrWhiteSpace(rawInput)) return;

            
            string cleanedInput = rawInput.Replace("\n", "").Replace("\r", "").Trim();

            Expression expr;
            try
            {
                expr = new Expression(cleanedInput);
            }
            catch 
            {
                g.DrawString("Invalid expression", Font, Brushes.Red, 1, 1);
                return;
            }

            // Plot settings
            float scale = 20f; // pixels per unit
            PointF? lastPoint = null;

            for (float x = -centerX / scale; x < centerX / scale; x += 0.1f)
            {
                expr.Parameters["x"] = x;

                try
                {
                    object result = expr.Evaluate();
                    double y = Convert.ToDouble(result);

                    float screenX = centerX + x * scale;
                    float screenY = centerY - (float)y * scale;

                    PointF currentPoint = new PointF(screenX, screenY);

                    if (lastPoint != null)
                    {
                        Pen pen = new Pen(Color.BlueViolet, 2);
                        g.DrawLine(pen, lastPoint.Value, currentPoint);
                    }

                    lastPoint = currentPoint;
                }
                catch
                {
                    lastPoint = null;
                }
            }
        }

       

        private void button19_Click(object sender, EventArgs e)
        {
            panel1.Invalidate();
        }
    }
}
