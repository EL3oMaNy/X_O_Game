using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace X_O_Game
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void btnoneplayer_Click(object sender, EventArgs e)
        {
            Frm_One_Player frm = new Frm_One_Player();
            frm.Show();
            this.Hide();
        }

        private void btntwoplayer_Click(object sender, EventArgs e)
        {
            Frm_Two_Player frm = new Frm_Two_Player();
            frm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
