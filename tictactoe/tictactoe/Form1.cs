using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace tictactoe
{
    
    public partial class Form1: Form
    {
        int rst= 0;
        int scorex = 0;
        int scoreo = 0;
        public Form1()
        {
            InitializeComponent();
        }
        private void locked() 
        {
            foreach (Button b in panel1.Controls)
            {
                
                b.Enabled = false;
            }
        }
        private void checker() 
        {
            //row
            if (A.Text != "" && A.Text == B.Text && B.Text == C.Text)
            {
                if (A.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (A.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }
            if (D.Text != "" && D.Text == E.Text && E.Text == F.Text)
            {
                if (D.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (D.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            } 
            if (G.Text != "" && G.Text == H.Text && H.Text == I.Text)
            {
                if (G.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (G.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }

            //col
            if (A.Text != "" && A.Text == D.Text && D.Text == G.Text)
            {
                if (A.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (A.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }
            if (B.Text != "" && B.Text == E.Text && E.Text == H.Text)
            {
                if (B.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (B.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }
            if (C.Text != "" && C.Text == F.Text && F.Text == I.Text)
            {
                if (C.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (C.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }
            //dia
            if (A.Text != "" && A.Text == E.Text && E.Text == I.Text)
            {
                if (A.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (A.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }
            if (C.Text != "" && C.Text == E.Text && E.Text == G.Text)
            {
                if (C.Text == "X") { label1.Text = "X won  !!!!"; locked(); }
                if (C.Text == "O") { label1.Text = "O won  !!!!"; locked(); }
            }
        }

        private void button(object sender, EventArgs e) 
        {
            Button b = sender as Button;

            if (b.Text == "")
            {
                if (rst == 0)
                {
                    b.Text = "X";
                    rst++;
                }else if (rst == 1)
                    {
                        b.Text = "O";
                        rst--;
                    }
                checker();
            }
        }


        private void button13_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button12_Click(object sender, EventArgs e)
        {

            if (label1.Text == "X won  !!!!")
            {
                scorex++;
                label4.Text = scorex.ToString();
            }
            else if (label1.Text == "O won  !!!!")
            {
                scoreo++;
                label6.Text = scoreo.ToString();
            }
            foreach (Button b in panel1.Controls)
            {
                b.Text = "";
                b.Enabled = true;
            }
            label1.Text = "Tic Tac Toe";

        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
