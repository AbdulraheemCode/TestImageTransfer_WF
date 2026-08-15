using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestImageTransfer_WF.Forms;

namespace TestImageTransfer_WF
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnPic_Click(object sender, EventArgs e)
        {
            Button btnPictuer = (Button)sender;

            switch (btnPictuer.Name)
            {
                
                case "btnPic1":
                    pbMain.Image = Properties.Resources.Boy;
                break;

                case "btnPic2":
                    pbMain.Image = Properties.Resources.Girl;
                break;

                case "btnPic3":
                    pbMain.Image = Properties.Resources.Strong;
                break;

                case "btnPic4":
                    pbMain.Image = Properties.Resources.Local_Driving_License_512;
                break;

                default:
                    pbMain.Image = Properties.Resources.Boy;
                    break;

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            pbMain.Image = Properties.Resources.Boy;
        }

        private void btnSubForm_Click(object sender, EventArgs e)
        {
            
            frmSubForm frm = new frmSubForm(this);
            this.Hide();
            frm.ShowDialog();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
