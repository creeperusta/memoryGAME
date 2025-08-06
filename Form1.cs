using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace memory
{
    public partial class Memorycardgame : Form
    {
        public Memorycardgame()
        {
            InitializeComponent();
        }
        Random rdnnumber = new Random();
        int firstClicked, secondClicked, thirdClicked, fourthClicked, fifthClicked, sixthClicked, seventhClicked, eighthClicked, ninthClicked;
        int timeClicked = 5;
        private void gametime_Tick(object sender, EventArgs e)
        {
            timeClicked--;
            time.Text= timeClicked.ToString();
            if (timeClicked == 0) 
            {
                Numbergroup.Visible = false;
                gametime.Stop();
            }
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void check_Click(object sender, EventArgs e)
        {
            Numbergroup.Visible= true;
            if (firstnumber.Text == firstanswer.Text && secondnumber.Text == secondanswer.Text && thirtnumber.Text == thitranswer.Text && fourthnumber.Text == fourthanswer.Text&&fivethnumber.Text==fivethanswer.Text&&sixthnumber.Text==sixthanswer.Text&& seventhnumber.Text==sevenanswer.Text&&eigthnumber.Text==eigthanswer.Text&&neunthanswer.Text==neunthnumber.Text)
            {
                firstnumber.BackColor = Color.Green;
                secondnumber.BackColor = Color.Green;
                thirtnumber.BackColor = Color.Green;
                fourthnumber.BackColor = Color.Green;
                fivethnumber.BackColor = Color.Green;
                sixthnumber.BackColor = Color.Green;
                seventhnumber.BackColor = Color.Green;
                eigthnumber.BackColor = Color.Green;
                neunthnumber.BackColor = Color.Green;   
            }
            else if (firstnumber.Text==firstanswer.Text)
            {
                firstnumber.BackColor = Color.Green;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthanswer.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
              neunthnumber.BackColor = Color.Red;
            }
            else if (secondnumber.Text == secondanswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Green;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
            else if (thirtnumber.Text==thitranswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Green;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
            else if (fourthnumber.Text==fourthanswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Green;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
            else if (fivethnumber.Text==fivethanswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Green;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
            else if (sixthnumber.Text==sixthanswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Green;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
            else if (seventhnumber.Text==sevenanswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Green;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
            else if (eigthnumber.Text==eigthanswer.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Green;
                neunthnumber.BackColor = Color.Red;
            }
            else if (neunthanswer.Text==neunthnumber.Text)
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Green;
            }
            else
            {
                firstnumber.BackColor = Color.Red;
                secondnumber.BackColor = Color.Red;
                thirtnumber.BackColor = Color.Red;
                fourthnumber.BackColor = Color.Red;
                fivethnumber.BackColor = Color.Red;
                sixthnumber.BackColor = Color.Red;
                seventhnumber.BackColor = Color.Red;
                eigthnumber.BackColor = Color.Red;
                neunthnumber.BackColor = Color.Red;
            }
        }

        private void Start_Click(object sender, EventArgs e)
        {
            gametime.Start();
            Start.Enabled = false;
            firstClicked = rdnnumber.Next(1, 10);
            secondClicked = rdnnumber.Next(1, 10);
            thirdClicked = rdnnumber.Next(1, 10);
            fourthClicked = rdnnumber.Next(1, 10);
            fifthClicked = rdnnumber.Next(1, 10);
            sixthClicked = rdnnumber.Next(1, 10);
            seventhClicked = rdnnumber.Next(1, 10);
            eighthClicked = rdnnumber.Next(1, 10);
            ninthClicked = rdnnumber.Next(1, 10);
            firstnumber.Text = firstClicked.ToString();
            secondnumber.Text = secondClicked.ToString();
            thirtnumber.Text = thirdClicked.ToString();
            fourthnumber.Text = fourthClicked.ToString();
            fivethnumber.Text = fifthClicked.ToString();
            sixthnumber.Text = sixthClicked.ToString();
            seventhnumber.Text = seventhClicked.ToString();
            eigthnumber.Text = eighthClicked.ToString();
            neunthnumber.Text = ninthClicked.ToString();
        }
    }
}
