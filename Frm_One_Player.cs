using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace X_O_Game
{
    public partial class Frm_One_Player : Form
    {
        public Frm_One_Player()
        {
            InitializeComponent();
            this.Load += Frm_One_Player_Load;
        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void WireUpButtonEvents()
        {
            foreach (Control c in Frm_OnePlayer_Load.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2Button)
                {
                    c.Click -= btn_click;
                    c.Click += btn_click;
                }
            }
        }
        public void btn_click(object sender, EventArgs e)
        {
            if (win) return;
            Guna.UI2.WinForms.Guna2Button btn = (Guna.UI2.WinForms.Guna2Button)sender;
            if (btn.Text.Equals(""))
            {
                btn.Text = "X";
                btn.ForeColor = Color.Yellow;
                buttons.Remove(btn);
                getthewinner();
                move.Start();
            }
        }

        List<Guna.UI2.WinForms.Guna2Button> buttons;
        Random rand = new Random();
        int player1 = 0;
        int player2 = 0;
        void loadbuttons()
        {
            buttons = new List<Guna.UI2.WinForms.Guna2Button> {btn1,btn2,btn3,btn4,btn5,btn6,btn7,btn8,btn9};
        }
        void wineffect(Guna.UI2.WinForms.Guna2Button b1, Guna.UI2.WinForms.Guna2Button b2, Guna.UI2.WinForms.Guna2Button b3)
        {
            b1.ForeColor = Color.FromArgb(115, 196, 232);
            b2.ForeColor = Color.FromArgb(115, 196, 232);
            b3.ForeColor = Color.FromArgb(115, 196, 232);
            if (b1.Text == "X")
            {
                player1++;
                lbl1.Text = player1.ToString();
            }
            else
            {
                player2++;
                lbl2.Text = player2.ToString();
            }
        }
        bool win = false;
        void getthewinner()
        {
            if (btn1.Text != "" && btn1.Text == btn2.Text && btn1.Text == btn3.Text)
            {
                wineffect(btn1, btn2, btn3);
                win = true;
            }
            else if (btn4.Text != "" && btn4.Text == btn5.Text && btn4.Text == btn6.Text)
            {
                wineffect(btn4, btn5, btn6);
                win = true;
            }
            else if (btn7.Text != "" && btn7.Text == btn8.Text && btn7.Text == btn9.Text)
            {
                wineffect(btn7, btn8, btn9);
                win = true;
            }
            else if (btn3.Text != "" && btn3.Text == btn6.Text && btn3.Text == btn9.Text)
            {
                wineffect(btn3, btn6, btn9);
                win = true;
            }
            else if (btn2.Text != "" && btn2.Text == btn5.Text && btn2.Text == btn8.Text)
            {
                wineffect(btn2, btn5, btn8);
                win = true;
            }
            else if (btn1.Text != "" && btn1.Text == btn4.Text && btn1.Text == btn7.Text)
            {
                wineffect(btn1, btn4, btn7);
                win = true;
            }
            else if (btn1.Text != "" && btn1.Text == btn5.Text && btn1.Text == btn9.Text)
            {
                wineffect(btn1, btn5, btn9);
                win = true;
            }
            else if (btn3.Text != "" && btn3.Text == btn5.Text && btn3.Text == btn7.Text)
            {
                wineffect(btn3, btn5, btn7);
                win = true;
            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmMain frm= new FrmMain();
            frm.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (buttons.Count > 0 && win == false)
            {
                int index = rand.Next(buttons.Count);
                if (buttons[index].Text == "")
                {
                    buttons[index].ForeColor = Color.Lime;
                    buttons[index].Text = "O";
                    buttons.RemoveAt(index);
                    getthewinner();
                    move.Stop();
                }
            }
        }

        private void btnplayagain_Click(object sender, EventArgs e)
        {
            loadbuttons();
            win = false;
            foreach (Control c in Frm_OnePlayer_Load.Controls)
            {
                if(c is Guna.UI2.WinForms.Guna2Button)
                {
                    c.Text = "";
                }
            }
        }

        private void btn_Up_Right_Click(object sender, EventArgs e)
        {

        }

        private void Frm_One_Player_Load(object sender, EventArgs e)
        {
            foreach(Control control in Frm_OnePlayer_Load.Controls)
            {
                if(control is Guna.UI2.WinForms.Guna2Button)
                {
                    control.Click += new System.EventHandler(btn_click);
                }
            }
            loadbuttons();
        }
    }
}
