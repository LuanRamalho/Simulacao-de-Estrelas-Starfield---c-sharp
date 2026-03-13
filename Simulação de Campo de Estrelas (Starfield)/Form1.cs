using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Starfield3D
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer; // Use o nome completo aqui
        private List<Star> stars;
        private Random rnd = new Random();
        private const int StarCount = 400;
        private float speed = 5f;

        public Form1()
        {
            this.DoubleBuffered = true; // Evita cintilação (flicker)
            this.BackColor = Color.Black;
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Simulação Starfield 3D";

            stars = new List<Star>();
            for (int i = 0; i < StarCount; i++)
            {
                stars.Add(CreateNewStar());
            }

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 16; // Aprox. 60 FPS
            timer.Tick += (s, e) => { UpdateStars(); this.Invalidate(); };
            timer.Start();
        }

        private Star CreateNewStar()
        {
            // Gera estrelas em coordenadas 3D aleatórias
            // Z é a profundidade
            return new Star
            {
                X = (float)(rnd.NextDouble() * 2000 - 1000),
                Y = (float)(rnd.NextDouble() * 2000 - 1000),
                Z = (float)(rnd.NextDouble() * 2000),
                OldZ = 0
            };
        }

        private void UpdateStars()
        {
            foreach (var star in stars)
            {
                star.OldZ = star.Z;
                star.Z -= speed; // Move a estrela em direção à "câmera"

                // Se a estrela passar da câmera, reinicia no fundo
                if (star.Z <= 1)
                {
                    var newStar = CreateNewStar();
                    star.X = newStar.X;
                    star.Y = newStar.Y;
                    star.Z = 2000;
                    star.OldZ = star.Z;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float cx = this.Width / 2;
            float cy = this.Height / 2;

            foreach (var star in stars)
            {
                // Projeção Perspectiva: x' = x / z, y' = y / z
                float x = (star.X / star.Z) * 500 + cx;
                float y = (star.Y / star.Z) * 500 + cy;

                // Tamanho baseado na proximidade (Z)
                float size = Math.Max(0.1f, (1 - star.Z / 2000) * 5);

                // Brilho baseado na proximidade
                int alpha = (int)((1 - star.Z / 2000) * 255);
                alpha = Math.Max(0, Math.Min(255, alpha));

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, 255, 255, 255)))
                {
                    g.FillEllipse(brush, x, y, size, size);
                }
                
                // Desenha um rastro (efeito de velocidade)
                if (star.OldZ > 0)
                {
                    float ox = (star.X / star.OldZ) * 500 + cx;
                    float oy = (star.Y / star.OldZ) * 500 + cy;
                    using (Pen p = new Pen(Color.FromArgb(alpha / 2, Color.White), size / 2))
                    {
                        g.DrawLine(p, x, y, ox, oy);
                    }
                }
            }
        }
    }

    public class Star
    {
        public float X, Y, Z, OldZ;
    }
}