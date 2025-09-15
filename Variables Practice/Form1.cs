using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Variables_Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string playerName;
            playerName = "Wayne Gretzky ";

            int playerNumber = 99;

            outputLabel.Text = playerName + "is number " + playerNumber;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double hours = 25;
            double pay = 18.75;
            double earned = hours * pay;

            outputLabel.Text = hours + " hours at $" + pay + " per hour equals $" + earned;
        }

        private void areaButton_Click(object sender, EventArgs e)
        {
            double radius = 15;
            double pi = 3.14;
            double area = radius * radius * pi;

            outputLabel.Text = "The area of circle with a radius of " + radius + "cm is " + area + "^2";
        }

        private void carpetButton_Click(object sender, EventArgs e)
        {
            double length = 8.5;
            double width = 6;
            double costPerMeter = 19.95;
            double area = length * width;
            double totalCost = costPerMeter * area;

            outputLabel.Text = "The area of a room with dimensions " + length + "m "+ width + "m" + " is 51m^2\nThe cost to carpet this area at $" + costPerMeter + "per square meter is $" + totalCost;
        }
    }
}
