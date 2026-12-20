using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace space_invader
{
    public partial class Form1 : Form
    {
        List<PictureBox> FireKiList = new List<PictureBox>();
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(EZInput.Keyboard.IsKeyPressed(EZInput.Key.LeftArrow))
            {
                player.Left -= 8;
            }
            if (EZInput.Keyboard.IsKeyPressed(EZInput.Key.RightArrow))
            {
                player.Left += 8;
            }
            if (EZInput.Keyboard.IsKeyPressed(EZInput.Key.Space))
            {
                Image img = Properties.Resources.laserGreen02;
                PictureBox fire = new PictureBox();
                fire.Width = 10;
                fire.Height = 20;
                fire.BackColor = Color.Transparent;
                fire.Image = img;
                fire.SizeMode = PictureBoxSizeMode.StretchImage;
                fire.Left = player.Left + (player.Width / 2) - 5;
                fire.Top = player.Top;

                FireKiList.Add(fire);
                this.Controls.Add(fire);
            }
            for (int i = FireKiList.Count - 1; i >= 0; i--)
            {
                PictureBox fire = FireKiList[i];
                fire.Top -= 20;

                if (fire.Bottom < 0)
                {
                    FireKiList.RemoveAt(i);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
