using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace _GraphicsWF
{

    public partial class Form1 : Form
    {
        Graphics g;

        public Form1()
        {
            InitializeComponent();
            label1.ForeColor = colors[ColorIndex - 1];
            
        }

        int ColorIndex = 1;
        

        List<Color> colors = new List<Color>() { Color.Red, Color.Blue};

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            g = e.Graphics;
          
            double R = 50;
            PointF O = new PointF(canvas.Width / 2, canvas.Height / 2);
            g.DrawParametricCurve(colors,
                t => R * -Math.Sin(t) + O.X,
                t => R * -Math.Cos(t) + O.Y,
                0, 1 * Math.PI,
                1000);

            
        }

        private void R1_Scroll(object sender, EventArgs e)
        {
            label2.ForeColor = Color.FromArgb(R1.Value, G1.Value, B1.Value);
            Refresh();
        }

        private void G1_Scroll(object sender, EventArgs e)
        {
            label2.ForeColor = Color.FromArgb(R1.Value, G1.Value, B1.Value);
            Refresh();
        }

        private void B1_Scroll(object sender, EventArgs e)
        {
            label2.ForeColor = Color.FromArgb(R1.Value, G1.Value, B1.Value);
            Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ColorIndex > 1)
            {
                ColorIndex--;
            }
            else
            {
                ColorIndex = colors.Count + 1;
            }
            if (ColorIndex < colors.Count + 1)
            {
                label1.Text = "Szín " + ColorIndex;
                label1.ForeColor = colors[ColorIndex - 1];
            }
            else
            {
                label1.Text = "Új Szín ";
                label1.ForeColor = Color.Black;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ColorIndex < colors.Count + 1)
            {
                ColorIndex++;
            }
            else
            {
                ColorIndex = 1;
            }
            if (ColorIndex < colors.Count + 1)
            {
                label1.Text = "Szín " + ColorIndex;
                label1.ForeColor = colors[ColorIndex - 1];
            }
            else
            {
                label1.Text = "Új Szín ";
                label1.ForeColor = Color.Black;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //add
            colors.Insert(ColorIndex-1,Color.FromArgb(R1.Value, G1.Value, B1.Value));
            Refresh();
            
            label1.Text = "Szín " + ColorIndex;
            label1.ForeColor = colors[ColorIndex-1];
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //update
            try
            {
                colors[ColorIndex - 1] = (Color.FromArgb(R1.Value, G1.Value, B1.Value));
                label1.ForeColor = colors[ColorIndex - 1];
                Refresh();
            }
            catch (Exception)
            {
                MessageBox.Show("Hiba! a kijelölt színt nem módosíthatod!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //delete
            try
            {
                if (colors.Count <= 2)
                    throw new Exception("Legalább 2 színnek lennie kell a listában!");

                colors.RemoveAt(ColorIndex -1);
                if (ColorIndex > colors.Count) { ColorIndex--; }
                label1.Text = "Szín " + ColorIndex;
                label1.ForeColor = colors[ColorIndex-1];
                Refresh();
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Hiba! a kijelölt színt nem törölheted!");
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }

    }

    public static class ExtensionGraphics
    {
       public delegate double RToR(double x);
       public delegate double RRToR(double x, double y);
       public static void DrawParametricCurve(this Graphics g,
       List<Color> colors,
       RToR X, RToR Y,
       double a, double b,
            float quality)
        {
            double t = a;
            double h = (b - a) / quality;
            PointF p1 = new PointF((float)X(t), (float)Y(t));

            int i = 1;

            int dR = colors[i].R - colors[i-1].R; float incR = dR / quality; float R = colors[i-1].R;
            int dG = colors[i].G - colors[i-1].G; float incG = dG / quality; float G = colors[i-1].G;
            int dB = colors[i].B - colors[i-1].B; float incB = dB / quality; float B = colors[i-1].B;
            bool half = false;
            int count = 0;
            
            while (t < b)
            {
                count++;
                if (count > (quality / (colors.Count - 1)))
                {
                    half = true;
                }

                if (!half)
                {
                    R += incR * (colors.Count -1); G += incG * (colors.Count -1); B += incB * (colors.Count -1);
                }
                else
                {
                    i++;
                    if (i <= colors.Count - 1)
                    {
                        dR = colors[i].R - colors[i - 1].R; incR = dR / quality; R = colors[i - 1].R;
                        dG = colors[i].G - colors[i - 1].G; incG = dG / quality; G = colors[i - 1].G;
                        dB = colors[i].B - colors[i - 1].B; incB = dB / quality; B = colors[i - 1].B;
                        half = false;
                        count = 0;
                    }                                                      
                }

                Color color = Color.FromArgb((int)R, (int)G, (int)B);

                Pen pen = new Pen(color, 3);

                t += h;

                PointF p2 = new PointF((float)X(t), (float)Y(t));
                g.DrawLine(pen, p1, p2);

                p1 = p2;
            }
        }
    }
}
