using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_10___Adding_to_Resources__Assignment_
{
    public partial class MainForm : Form
    {

        Random generator = new Random();
        int randomnumber;

        public MainForm()
        {
            InitializeComponent();
        }

        private void txtinstruction_TextChanged(object sender, EventArgs e)
        {

        }

        private void radcpu_CheckedChanged(object sender, EventArgs e)
        {
            radcpu.Checked = true;
            if (radcpu.Checked)
            {
                txtinfo.BackColor = Color.Thistle;
                txtinfo.ForeColor = Color.White;
                txtinfo.Visible = true;
                txtinfo.Text = "The CPU (Central Processing Unit) is the brain of the computer. It processes instructions and performs calculations to execute tasks.";
                imgcomponent.Visible = true;
                imgcomponent.Image = Properties.Resources.CPU;
                imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void radram_CheckedChanged(object sender, EventArgs e)
        {
            radram.Checked = true;
            if (radram.Checked)
            {
                txtinfo.Visible = true;
                txtinfo.Text = "RAM (Random Access Memory) is a type of computer memory that temporarily stores data and instructions that the CPU needs while performing tasks. It allows for quick access to data, improving overall system performance.";
                imgcomponent.Visible = true;
                imgcomponent.Image = Properties.Resources.RAM;
                imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
            }
          
        }

        private void radpowersupply_CheckedChanged(object sender, EventArgs e)
        {
            radpowersupply.Checked = true;
            if (radpowersupply.Checked)
            {
                txtinfo.Visible = true;
                txtinfo.Text = "The Power Supply Unit (PSU) is responsible for converting electrical power from an outlet into usable power for the computer's components. It provides the necessary voltage and current to ensure the proper functioning of the system.";
                imgcomponent.Visible = true;
                imgcomponent.Image = Properties.Resources.Power_Supply;
                imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void radinput_CheckedChanged(object sender, EventArgs e)
        {
            radinput.Checked = true;
            if (radinput.Checked)
            {
                txtinfo.Visible = true;
                txtinfo.Text = "Input devices are peripherals that allow users to interact with the computer and provide data or commands. Examples include keyboards, mice, and touchscreens.";
                randomnumber = generator.Next(1, 2);
                if (randomnumber == 1)
                {
                    imgcomponent.Visible = true;
                    imgcomponent.Image = Properties.Resources.Keyboard;
                    imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else if (randomnumber == 2)
                {
                    imgcomponent.Visible = true;
                    imgcomponent.Image = Properties.Resources.Mouse;
                    imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private void radoutput_CheckedChanged(object sender, EventArgs e)
        {
            radoutput.Checked = true;
            if (radoutput.Checked)
            {
                txtinfo.Visible = true;
                txtinfo.Text = "Output devices are peripherals that receive data from the computer and present it to the user. Examples include monitors, printers, and speakers.";
                randomnumber = generator.Next(1, 2);
                if (randomnumber == 1)
                {
                    imgcomponent.Visible = true;
                    imgcomponent.Image = Properties.Resources.Headphones;
                    imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else if (randomnumber == 2)
                {
                    imgcomponent.Visible = true;
                    imgcomponent.Image = Properties.Resources.Monitor;
                    imgcomponent.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }
  
    }
}
