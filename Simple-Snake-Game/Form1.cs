using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Simple_Snake_Game
{
    public partial class Form1 : Form
    {
        private int high_score;
        private int current_score;
        private bool game_status = false;
        Random rnd = new Random();
        public int High_score { set { high_score = value; } get { return high_score; } }
        public int Current_score { set { current_score = value; } get { return current_score; } }
        public bool Game_status { set { game_status = value; } get { return game_status; } }
        public Form1()
        {
            InitializeComponent();
        }
        private void Eat()
        {
            pnlGround.Controls.Remove(picfood);
            picfood.Dispose();
            this.Current_score++;
            lblCurrentScore.Text = this.Current_score.ToString();
            Create_food();
        }
        private void Create_food()
        {
            int x = rnd.Next(0,pnlGround.Width-10);
            int y = rnd.Next(0,pnlGround.Height-10);

            this.picfood = new PictureBox();
            picfood.Width = 10;
            picfood.Height = 10;
            picfood.BackColor = Color.OrangeRed;
            picfood.Parent = this.pnlGround;
            pnlGround.Controls.Add(picfood);
            picfood.Location = new Point(x, y);
        }
        private void Pause_game()
        {
            btnStart.Enabled = true;
            Stop_snake();
            MessageBox.Show("The game has paused. Click Start to continue.");
        }
        private void Stop_snake()
        {
            timerTop.Stop();
            timerDown.Stop();
            timerLeft.Stop();
            timerRight.Stop();
        }
        private void Check_collision()
        {
            if (picSnake.Top<0 || picSnake.Top>pnlGround.Height-15 || picSnake.Left<0 || picSnake.Left>pnlGround.Width-15 )
            {
                Stop_snake();
                this.game_status = false;
                picSnake.Location = new Point(68, 412);
                btnStart.Enabled = true;
                btnPause.Enabled = false;
                MessageBox.Show($"you lose \n you score in this chance is : {this.Current_score}");
                if (this.Current_score > this.High_score)
                {
                    this.High_score += this.Current_score;
                    this.Current_score = 0;
                }
                else
                {
                    this.Current_score = 0;
                }
            }
            lblHighscore.Text = this.High_score.ToString();
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (this.Game_status)
            {
                switch (e.KeyCode)
                {
                    case Keys.W:
                        if (!timerDown.Enabled)
                        {
                            Stop_snake();
                            timerTop.Start();
                        }
                        break;

                    case Keys.S:
                        if (!timerTop.Enabled)
                        {
                            Stop_snake();
                            timerDown.Start();
                        }
                        break;

                    case Keys.A:
                        if (!timerRight.Enabled)
                        {
                            Stop_snake();
                            timerLeft.Start();
                        }
                        break;

                    case Keys.D:
                        if (!timerLeft.Enabled)
                        {
                            Stop_snake();
                            timerRight.Start();
                        }
                        break;
                }
            }
        }
        private void timerDown_Tick(object sender, EventArgs e)
        {
            picSnake.Top += 5;
            Check_collision();
            if (picSnake.Bounds.IntersectsWith(picfood.Bounds))
                Eat();
        }
        private void timerLeft_Tick(object sender, EventArgs e)
        {
            picSnake.Left -= 5;
            Check_collision();
            if (picSnake.Bounds.IntersectsWith(picfood.Bounds))
                Eat();
        }
        private void timerRight_Tick(object sender, EventArgs e)
        {
            picSnake.Left += 5;
            Check_collision();
            if (picSnake.Bounds.IntersectsWith(picfood.Bounds))
                Eat();
        }
        private void timerTop_Tick(object sender, EventArgs e)
        {
            picSnake.Top -= 5;
            Check_collision();
            if (picSnake.Bounds.IntersectsWith(picfood.Bounds))
                Eat();
        }

        private void btnExite_Click(object sender, EventArgs e)
        {
            if (game_status == true)
            {
                Stop_snake();
                MessageBox.Show($"end game\n your score is : {this.Current_score}");
                if (this.Current_score > this.High_score)
                {
                    this.High_score += this.Current_score;
                    this.Current_score = 0;
                }
                else
                {
                    this.Current_score = 0;
                }
                MessageBox.Show("bye");
                this.Close();
            }
            else
            {
                MessageBox.Show("Bye");
                this.Close();
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            Stop_snake();
            this.Game_status = false;
            btnStart.Enabled = true;
            btnPause.Enabled = false;
            btnRestart.Enabled = false;
            picSnake.Location = new Point(68, 412);
            MessageBox.Show($"end game\n your score in this chance is : {this.Current_score}");
            lblCurrentScore.Text = 0.ToString();
            if(this.Current_score > this.High_score)
            {
                this.High_score += this.Current_score;
                this.Current_score = 0;
                lblHighscore.Text = this.High_score.ToString();
            }
            else
            {
                this.Current_score = 0;
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            Pause_game();
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            timerTop.Start();
            if (this.Game_status == false)
            {
                Create_food();
            }
            this.Game_status = true;
            btnStart.Enabled = false;
            btnPause.Enabled = true;
            btnRestart.Enabled = true;
        }

    }
}
