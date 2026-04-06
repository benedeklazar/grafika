using System;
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
        }



        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            g = e.Graphics;

            double R = 50;
            PointF O = new PointF(canvas.Width / 2, canvas.Height / 2);
            g.DrawParametricCurve(Color.FromArgb(R1.Value, G1.Value, B1.Value), Color.FromArgb(R2.Value, G2.Value, B2.Value), width1.Value, width2.Value,
                t => R * t,
                t => R * Math.Sin(t) + O.Y,
                0, 4 * Math.PI,
                1000);

            //g.DrawParametricCurve(new Pen(Color.DarkCyan, 3f),
            //    t => t,
            //    t => Math.Sin(t),
            //    -2 * Math.PI, 2 * Math.PI,
            //    75, 
            //    canvas.Width / 2, canvas.Height / 2, 500);

            //double a = -2 * Math.PI;
            //double b = 2 * Math.PI;
            //double t = a;
            //double h = (b - a) / 500.0;
            //float scale = 50;
            //PointF O = new PointF(canvas.Width / 2, canvas.Height / 2);
            //PointF p0 = new PointF(scale * (float)t + O.X, 
            //                       scale * (float)Math.Sin(t) + O.Y);
            //while (t < b)
            //{
            //    t += h;
            //    PointF p1 = new PointF(scale * (float)t + O.X,
            //                           scale * (float)Math.Sin(t) + O.Y);
            //    g.DrawLine(Pens.Black, p0, p1);
            //    p0 = p1;
            //}
        }
        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            switch (e.Button)
            {
                case MouseButtons.Left:
                    break;
                case MouseButtons.Right:
                    break;
                default:
                    break;
            }
        }
        private void canvas_MouseUp(object sender, MouseEventArgs e)
        {
            switch (e.Button)
            {
                case MouseButtons.Left:
                    break;
                case MouseButtons.Right:
                    break;
                default:
                    break;
            }
        }
        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void R1_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void G1_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void B1_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void R2_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void G2_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void B2_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void width1_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }

        private void width2_Scroll(object sender, EventArgs e)
        {
            Refresh();
        }
    }

    public static class ExtensionGraphics
    {
        public delegate double RToR(double x);
        public delegate double RRToR(double x, double y);
        public static void DrawParametricCurve(this Graphics g,
       Color color1, Color color2,
       float witdh1, float width2,
       RToR X, RToR Y,
       double a, double b,
            float quality)
        {
            double t = a;
            double h = (b - a) / quality;
            PointF p1 = new PointF((float)X(t), (float)Y(t));

            int dW = (int)width2 - (int)witdh1; float incW = dW / quality; float W = witdh1;

            int dR = color2.R - color1.R; float incR = dR / quality; float R = color1.R;
            int dG = color2.G - color1.G; float incG = dG / quality; float G = color1.G;
            int dB = color2.B - color1.B; float incB = dB / quality; float B = color1.B;
            bool half = false;
            int count = 0;
            while (t < b)
            {
                count++;
                if (count > (quality / 2))
                {
                    half = true;
                }

                if (!half)
                {
                    R += incR * 2; G += incG * 2; B += incB * 2;
                    W += incW * 2;
                }
                else
                {
                    R -= incR * 2; G -= incG * 2; B -= incB * 2;
                    W -= incW * 2;
                }

                Color color = Color.FromArgb((int)R, (int)G, (int)B);

                Pen pen = new Pen(color, W);

                t += h;

                PointF p2 = new PointF((float)X(t), (float)Y(t));
                g.DrawLine(pen, p1, p2);

                p1 = p2;
            }
        }
    }
}
