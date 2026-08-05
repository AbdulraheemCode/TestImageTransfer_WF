using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestImageTransfer_WF
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnPic1_Click(object sender, EventArgs e)
        {
            pbMain.Image = Properties.Resources.Boy;
        }

        private void btnPic2_Click(object sender, EventArgs e)
        {
            pbMain.Image = Properties.Resources.Girl;
        }

        private void btnPic3_Click(object sender, EventArgs e)
        {
            pbMain.Image = Properties.Resources.Strong;
        }
    }
}
