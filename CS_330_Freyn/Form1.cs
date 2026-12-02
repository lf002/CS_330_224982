using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace CS_330_Freyn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            trackBar1.Value = 0;
            trackBar2.Value = 0;
            trackBar3.Value = 0;
            lblPanelColor.BackColor = Color.FromArgb(trackBar1.Value, trackBar2.Value, trackBar3.Value);






        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblBrightness_Click(object sender, EventArgs e)
        {
            lblBrightness.Text = trackBar1.Value.ToString();
        }

    }
}
