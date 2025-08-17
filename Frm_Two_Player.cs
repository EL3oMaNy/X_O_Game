using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace X_O_Game
{
    public partial class Frm_Two_Player : Form
    {
        public Frm_Two_Player()
        {
            InitializeComponent();
            this.Load += Frm_Two_Player_Load;
        }

        int xo = 0;
        int player1 = 0;
        int player2 = 0;
        bool win = false;

        List<Guna2Button> cells;

        private void Frm_Two_Player_Load(object sender, EventArgs e)
        {
            var cells = new[] { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            foreach (var b in cells)
            {
                b.Click -= btn_click;
                b.Click += btn_click;
                b.BringToFront();
            }

            LayoutButtons();

            guna2Panel5.Resize -= (s, ea) => LayoutButtons();
            guna2Panel5.Resize += (s, ea) => LayoutButtons();

            SafeSendToBack(panel2, panel3, panel4, panel5, panel6, panel7, panel8, panel9);
        }

        private void SafeSendToBack(params Control[] controls)
        {
            foreach (var c in controls)
                if (c != null) c.SendToBack();
        }
        private void LayoutButtons()
        {
            int x0 = 0;
            int x1 = panel4.Left;
            int x2 = panel2.Left;
            int x3 = guna2Panel5.Width;

            int y0 = 0;
            int y1 = panel6.Top;
            int y2 = panel8.Top;
            int y3 = guna2Panel5.Height;

            int pad = 10;

            var cols = new[] { (x0, x1), (x1, x2), (x2, x3) };
            var rows = new[] { (y0, y1), (y1, y2), (y2, y3) };

            Guna.UI2.WinForms.Guna2Button[,] B =
            {
        { btn1, btn2, btn3 },
        { btn4, btn5, btn6 },
        { btn7, btn8, btn9 }
    };

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int left = cols[c].Item1 + pad;
                    int top = rows[r].Item1 + pad;
                    int width = (cols[c].Item2 - cols[c].Item1) - pad * 2;
                    int height = (rows[r].Item2 - rows[r].Item1) - pad * 2;

                    var btn = B[r, c];
                    btn.SetBounds(left, top, width, height);

                    btn.BringToFront();
                    btn.TextAlign = HorizontalAlignment.Center;
                }
            }

            panel2.SendToBack();
            panel3.SendToBack();
            panel4.SendToBack();
            panel5.SendToBack();
            panel6.SendToBack();
            panel7.SendToBack();
            panel8.SendToBack();
            panel9.SendToBack();
        }


        void btn_click(object sender, EventArgs e)
        {

            if (win) return;

            var btn = (Guna2Button)sender;
            if (btn.Text.Length == 0)
            {
                if (xo % 2 == 0)
                {
                    btn.Text = "X";
                    btn.ForeColor = Color.Yellow;
                }
                else
                {
                    btn.Text = "O";
                    btn.ForeColor = Color.Red;
                }

                xo++;
                getthewinner();
            }
        }

        void wineffect(Guna2Button b1, Guna2Button b2, Guna2Button b3)
        {
            var winColor = Color.FromArgb(115, 196, 232);
            b1.ForeColor = b2.ForeColor = b3.ForeColor = winColor;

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
            win = true;
        }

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
        List<Guna.UI2.WinForms.Guna2Button> buttons;
        private void btnoneplayer_Click(object sender, EventArgs e)
        {
            loadbuttons();
            win = false;
            foreach (Control c in guna2Panel5.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2Button)
                {
                    c.Text = "";
                }
            }
        }
        void loadbuttons()
        {
            buttons = new List<Guna.UI2.WinForms.Guna2Button> { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            var frm = new FrmMain();
            frm.Show();
        }
        private void label2_Click(object sender, EventArgs e) { }
        private void guna2Panel5_Paint(object sender, PaintEventArgs e) { }
        private void move_Tick(object sender, EventArgs e) { }
    }
}
