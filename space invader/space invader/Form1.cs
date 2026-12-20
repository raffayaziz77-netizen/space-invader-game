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
                player.Left += 8s;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
