using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestImageTransfer_WF.Forms
{
    public partial class frmSubForm : Form
    {
        public frmSubForm()
        {
            InitializeComponent();
        }

        private void frmSubForm_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }

        private void _ResetDefaultValues()
        {

            tbFirstName.Clear();
            tbSecondName.Clear();
            tbThirdName.Clear();
            tbLastName.Clear();
            lblFullName.Text = "";
            btnPrint.Enabled = false;

        }

        private void AllTextBoxes_TextChanged(object sender, EventArgs e)
        {
            btnPrint.Enabled = _CheckFillAllTextBoxesInfo();
        }

        private bool _CheckFillAllTextBoxesInfo()
        {
            return
                (

                    !string.IsNullOrWhiteSpace(tbFirstName.Text) &&
                    !string.IsNullOrWhiteSpace(tbSecondName.Text) &&
                    !string.IsNullOrWhiteSpace(tbThirdName.Text) &&
                    !string.IsNullOrWhiteSpace(tbLastName.Text)
                );
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            string FullName =
                tbFirstName.Text + " " +
                tbSecondName.Text + " " +
                tbThirdName.Text + " " +
                tbLastName.Text;

            lblFullName.Text = FullName;

        }
    }
}
