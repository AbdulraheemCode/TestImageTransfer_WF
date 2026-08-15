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
        private frmMain _frmMain;

        public frmSubForm(frmMain frmM)
        {
            InitializeComponent();
            _frmMain = frmM;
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
            btnClear.Enabled = false;
            tbFirstName.Focus();

        }

        private void AllTextBoxes_TextChanged(object sender, EventArgs e)
        {
            btnPrint.Enabled = _CheckFillAllTextBoxesInfo();
            btnClear.Enabled = _IsAnyTextBoxEmpty();
        }

        private bool _IsAnyTextBoxEmpty()
        {
            return !string.IsNullOrWhiteSpace(tbFirstName.Text)
                || !string.IsNullOrWhiteSpace(tbSecondName.Text)
                || !string.IsNullOrWhiteSpace(tbThirdName.Text)
                || !string.IsNullOrWhiteSpace(tbLastName.Text);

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {

            _frmMain.Show();
            this.Close();

        }

    }
}
