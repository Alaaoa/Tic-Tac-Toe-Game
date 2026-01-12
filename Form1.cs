using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string currentPlayer;
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls) {
                if (c is PictureBox pb) { 
                pb.Image = Resources.question_mark_96;
                    pb.Tag = "empty";
                }
            }
            //pictureBox1.Image = Resources.question_mark_96;
            //pictureBox2.Image = Resources.question_mark_96;
            //pictureBox3.Image = Resources.question_mark_96;
            //pictureBox4.Image = Resources.question_mark_96;
            //pictureBox5.Image = Resources.question_mark_96;
            //pictureBox6.Image = Resources.question_mark_96;
            //pictureBox7.Image = Resources.question_mark_96;
            //pictureBox8.Image = Resources.question_mark_96;
            //pictureBox9.Image = Resources.question_mark_96;

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color white = Color.FromArgb(255, 255, 255, 255);

            Pen myPen = new Pen(white);
            myPen.Width = 5;

            myPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            myPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            //draw Horizental lines
            e.Graphics.DrawLine(myPen, 400, 300, 1050, 300);
            e.Graphics.DrawLine(myPen, 400, 460, 1050, 460);

            //draw Vertical lines
            e.Graphics.DrawLine(myPen, 610, 140, 610, 620);
            e.Graphics.DrawLine(myPen, 840, 140, 840, 620);

        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            this.Text = $"X = {e.X} , Y = {e.Y}";
        }

        private void ShowTheWinnerd()
        {
           if (moveCount!=9)
                label3.Text = currentPlayer + " Wins!";
           else 
                //label3.Text = label2.Text;
                label2.Visible = false; 
            //if (label2.) { }
            // label3.Text = label2.Tag.
        }

        private void DisableBoard()
        {
            foreach (Control c in Controls)
                if (c is PictureBox pb)
                    pb.Enabled = false;
            ShowTheWinnerd();
           // label3.Text = label2.Tag.
        }

        private void EnableBoard()
        {
            foreach (Control c in Controls)
                if (c is PictureBox pb)
                    pb.Enabled = true;
        }

        private void ColorTheLine(params PictureBox[] boxes)
        {
            foreach (var pb in boxes)
            {
                pb.BackColor = Color.Aqua;
            }

            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK);

            DisableBoard();
        }

        private bool CheckLine(PictureBox a, PictureBox b, PictureBox c)
        {
            return a.Tag?.ToString() != "empty" &&
                   a.Tag?.ToString() == b.Tag?.ToString() &&
                   b.Tag?.ToString() == c.Tag?.ToString();
        }



        private void CheckWin()
        {
           
            if (CheckLine(pictureBox1, pictureBox2, pictureBox3))
                ColorTheLine(pictureBox1, pictureBox2, pictureBox3);

            else if (CheckLine(pictureBox4, pictureBox5, pictureBox6))
                ColorTheLine(pictureBox4, pictureBox5, pictureBox6);

            else if (CheckLine(pictureBox7, pictureBox8, pictureBox9))
                ColorTheLine(pictureBox7, pictureBox8, pictureBox9);

            else if (CheckLine(pictureBox1, pictureBox4, pictureBox7))
                ColorTheLine(pictureBox1, pictureBox4, pictureBox7);

            else if (CheckLine(pictureBox2, pictureBox5, pictureBox8))
                ColorTheLine(pictureBox2, pictureBox5, pictureBox8);

            else if (CheckLine(pictureBox3, pictureBox6, pictureBox9))
                ColorTheLine(pictureBox3, pictureBox6, pictureBox9);

            else if (CheckLine(pictureBox1, pictureBox5, pictureBox9))
                ColorTheLine(pictureBox1, pictureBox5, pictureBox9);

            else if (CheckLine(pictureBox3, pictureBox5, pictureBox7))
                ColorTheLine(pictureBox3, pictureBox5, pictureBox7);
            //
           else if (moveCount == 9)
            {
                label5.Text = moveCount.ToString();
                label3.Text = "Draw";
                DisableBoard();
            }

        }
        private int moveCount = 0;

        private void PlayerSwitch(PictureBox picBox)
        {
            currentPlayer = label2.Text;
            if (label2.Text == "Player1") { label2.Text = "Player2"; picBox.Image = Resources.O; picBox.Tag = "O";
            }
            else
            { label2.Text = "Player1"; picBox.Image = Resources.X; picBox.Tag = "X"; }
        }
        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            //PlayerSwitch(pictureBox1_MouseClick);
        }
        private void changeIt(PictureBox pb) 
        
        {
            if (pb.Tag?.ToString() == "empty")
            {
                moveCount++;
                PlayerSwitch(pb);
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //Image CurrentImage;

            //CurrentImage = Resources.question_mark_96;
            //pictureBox1.Image = CurrentImage;

            changeIt(sender as PictureBox);
            CheckWin();




        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            //label5.Text = Resources.question_mark_96.ToString();
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
           
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            changeIt(sender as PictureBox);
            CheckWin();

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            changeIt(sender as PictureBox);
            CheckWin();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            moveCount = 0;

            foreach (Control c in this.Controls)
            {
                if (c is PictureBox Pb) {
                    Pb.Image = Resources.question_mark_96;
                    Pb.BackColor = Color.Black;
                    Pb.Tag = "empty";
                }
            }
            label2.Visible = true;
            label2.Text = "Player1";
            label3.Text = "";
            EnableBoard();
            //EnableBoard();
        }
    }
}
