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
        public MainForm()
        {
            InitializeComponent();

            Random generator = new Random();
            int randomnumber;
        }

        private void txtinstruction_TextChanged(object sender, EventArgs e)
        {

        }

        private void radcpu_CheckedChanged(object sender, EventArgs e)
        {
            radcpu.Checked = true;
            if (radcpu.Checked)
            {
                txtinstruction.Text = "The CPU (Central Processing Unit) is the brain of the computer. It processes instructions and performs calculations to execute tasks.";
                imgcomponent.Image = Properties.Resources.CPU;
            }
        }

        private void radram_CheckedChanged(object sender, EventArgs e)
        {
            radram.Checked = true;
            if (radram.Checked)
            {
                txtinstruction.Text = "RAM (Random Access Memory) is a type of computer memory that temporarily stores data and instructions that the CPU needs while performing tasks. It allows for quick access to data, improving overall system performance.";
                imgcomponent.Image = Properties.Resources.RAM;
            }
          
        }

        private void radpowersupply_CheckedChanged(object sender, EventArgs e)
        {
            radpowersupply.Checked = true;
            if (radpowersupply.Checked)
            {
                txtinstruction.Text = "The Power Supply Unit (PSU) is responsible for converting electrical power from an outlet into usable power for the computer's components. It provides the necessary voltage and current to ensure the proper functioning of the system.";
                imgcomponent.Image = Properties.Resources.Power_Supply;
            }
        }

        private void radinput_CheckedChanged(object sender, EventArgs e)
        {
            radinput.Checked = true;
            if (radinput.Checked)
            {
                txtinstruction.Text = "Input devices are peripherals that allow users to interact with the computer and provide data or commands. Examples include keyboards, mice, and touchscreens.";
                randomnumber = generator.Next(1, 2);
                if (NumericUpDown )
            }
        }

        private void radoutput_CheckedChanged(object sender, EventArgs e)
        {

        }
  
    }
}
