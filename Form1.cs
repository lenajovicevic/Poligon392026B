using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace poligon392026B
{
    public partial class Form1 : Form
    {
        Tacka[] temena;
        int br_temena;
        Poligon radni;
        bool fleg_Crtaj = false;

        public Form1()
        {
            InitializeComponent();
            panel1.Paint += panel1_Paint;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            temena= new Tacka[20];
            br_temena = 0;
            fleg_Crtaj = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(textBox1.Text);
            double y = Convert.ToDouble(textBox2.Text);
            Tacka nova = new Tacka();
            nova.x = x;
            nova.y = y;
            temena[br_temena] = nova;
            listBox1.Items.Add(x.ToString() + " " + y.ToString());
            br_temena++;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            radni = new Poligon(br_temena, temena);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (radni != null) radni.snimi();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (radni.konveksan()) label3.Text = "Konveksan";
            else label3.Text = "Nije konveksan";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (radni.prost()) label4.Text = "Prost";
            else label4.Text = "Nije prost";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (radni != null) label5.Text = Convert.ToString(radni.povrsina());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add(Poligon.ucitaj());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (br_temena < 3)
            {
                MessageBox.Show("Potrebna su bar 3 temena da bi se nacrtao poligon.");
                return;
            }
            fleg_Crtaj = true;
            panel1.Invalidate();
            panel1.Refresh();

        }

        private Point TransformisiTacku(Tacka t, int panelWidth, int panelHeight)
        {
            int x_piksel = panelWidth / 2 + (int)(t.x * 20);
            int y_piksel = panelHeight / 2 - (int)(t.y * 30);
            return new Point(x_piksel, y_piksel);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (fleg_Crtaj && br_temena >= 3)
            {
                Graphics dr = e.Graphics;
                dr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int w = panel1.ClientSize.Width;
                int h = panel1.ClientSize.Height;

                Point[] poeniZaCrtanje = new Point[br_temena];
                for (int i = 0; i < br_temena; i++)
                {
                    poeniZaCrtanje[i] = TransformisiTacku(temena[i], w, h);
                }

                using (Pen olovka = new Pen(Color.Black, 2))
                {
                    dr.DrawPolygon(olovka, poeniZaCrtanje);
                }

                using (SolidBrush cetka = new SolidBrush(Color.Red))
                {
                    foreach (Point p in poeniZaCrtanje)
                    {
                        dr.FillEllipse(cetka, p.X - 4, p.Y - 4, 8, 8);
                    }
                }
            }
        }
    }
}
