namespace Topic_10___Adding_to_Resources__Assignment_
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.radcpu = new System.Windows.Forms.RadioButton();
            this.radram = new System.Windows.Forms.RadioButton();
            this.radpowersupply = new System.Windows.Forms.RadioButton();
            this.radinput = new System.Windows.Forms.RadioButton();
            this.radoutput = new System.Windows.Forms.RadioButton();
            this.imgcomponent = new System.Windows.Forms.PictureBox();
            this.txtinfo = new System.Windows.Forms.TextBox();
            this.txtinstruction = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgcomponent)).BeginInit();
            this.SuspendLayout();
            // 
            // radcpu
            // 
            this.radcpu.AutoSize = true;
            this.radcpu.Cursor = System.Windows.Forms.Cursors.Cross;
            this.radcpu.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radcpu.Location = new System.Drawing.Point(59, 127);
            this.radcpu.Name = "radcpu";
            this.radcpu.Size = new System.Drawing.Size(67, 25);
            this.radcpu.TabIndex = 1;
            this.radcpu.Text = "CPU";
            this.radcpu.UseVisualStyleBackColor = true;
            this.radcpu.CheckedChanged += new System.EventHandler(this.radcpu_CheckedChanged);
            // 
            // radram
            // 
            this.radram.AutoSize = true;
            this.radram.Cursor = System.Windows.Forms.Cursors.Cross;
            this.radram.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radram.Location = new System.Drawing.Point(59, 178);
            this.radram.Name = "radram";
            this.radram.Size = new System.Drawing.Size(67, 25);
            this.radram.TabIndex = 3;
            this.radram.Text = "RAM";
            this.radram.UseVisualStyleBackColor = true;
            this.radram.CheckedChanged += new System.EventHandler(this.radram_CheckedChanged);
            // 
            // radpowersupply
            // 
            this.radpowersupply.AutoSize = true;
            this.radpowersupply.Cursor = System.Windows.Forms.Cursors.Cross;
            this.radpowersupply.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radpowersupply.Location = new System.Drawing.Point(59, 229);
            this.radpowersupply.Name = "radpowersupply";
            this.radpowersupply.Size = new System.Drawing.Size(168, 25);
            this.radpowersupply.TabIndex = 4;
            this.radpowersupply.Text = "POWER SUPPLY";
            this.radpowersupply.UseVisualStyleBackColor = true;
            this.radpowersupply.CheckedChanged += new System.EventHandler(this.radpowersupply_CheckedChanged);
            // 
            // radinput
            // 
            this.radinput.AutoSize = true;
            this.radinput.Cursor = System.Windows.Forms.Cursors.Cross;
            this.radinput.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radinput.Location = new System.Drawing.Point(59, 282);
            this.radinput.Name = "radinput";
            this.radinput.Size = new System.Drawing.Size(225, 25);
            this.radinput.TabIndex = 5;
            this.radinput.Text = "INPUT PRERIPHERALS";
            this.radinput.UseVisualStyleBackColor = true;
            this.radinput.CheckedChanged += new System.EventHandler(this.radinput_CheckedChanged);
            // 
            // radoutput
            // 
            this.radoutput.AutoSize = true;
            this.radoutput.Cursor = System.Windows.Forms.Cursors.Cross;
            this.radoutput.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radoutput.Location = new System.Drawing.Point(59, 331);
            this.radoutput.Name = "radoutput";
            this.radoutput.Size = new System.Drawing.Size(245, 25);
            this.radoutput.TabIndex = 6;
            this.radoutput.Text = "OUTPUT PRERIPHERALS";
            this.radoutput.UseVisualStyleBackColor = true;
            this.radoutput.CheckedChanged += new System.EventHandler(this.radoutput_CheckedChanged);
            // 
            // imgcomponent
            // 
            this.imgcomponent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.imgcomponent.Location = new System.Drawing.Point(389, 127);
            this.imgcomponent.Name = "imgcomponent";
            this.imgcomponent.Size = new System.Drawing.Size(363, 167);
            this.imgcomponent.TabIndex = 0;
            this.imgcomponent.TabStop = false;
            this.imgcomponent.Visible = false;
            // 
            // txtinfo
            // 
            this.txtinfo.BackColor = System.Drawing.Color.Black;
            this.txtinfo.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtinfo.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinfo.ForeColor = System.Drawing.SystemColors.Info;
            this.txtinfo.Location = new System.Drawing.Point(389, 300);
            this.txtinfo.Multiline = true;
            this.txtinfo.Name = "txtinfo";
            this.txtinfo.ReadOnly = true;
            this.txtinfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtinfo.Size = new System.Drawing.Size(363, 56);
            this.txtinfo.TabIndex = 7;
            this.txtinfo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtinfo.Visible = false;
            // 
            // txtinstruction
            // 
            this.txtinstruction.BackColor = System.Drawing.Color.Black;
            this.txtinstruction.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtinstruction.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinstruction.ForeColor = System.Drawing.SystemColors.Info;
            this.txtinstruction.Location = new System.Drawing.Point(59, 49);
            this.txtinstruction.Name = "txtinstruction";
            this.txtinstruction.ReadOnly = true;
            this.txtinstruction.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtinstruction.Size = new System.Drawing.Size(693, 29);
            this.txtinstruction.TabIndex = 8;
            this.txtinstruction.Text = "Click the following to explore more about what is in computers!";
            this.txtinstruction.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtinstruction.TextChanged += new System.EventHandler(this.txtinstruction_TextChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Topic_10___Adding_to_Resources__Assignment_.Properties.Resources.Neon_Cyberpunk_Backdrop;
            this.ClientSize = new System.Drawing.Size(800, 419);
            this.Controls.Add(this.txtinstruction);
            this.Controls.Add(this.txtinfo);
            this.Controls.Add(this.imgcomponent);
            this.Controls.Add(this.radoutput);
            this.Controls.Add(this.radinput);
            this.Controls.Add(this.radpowersupply);
            this.Controls.Add(this.radram);
            this.Controls.Add(this.radcpu);
            this.Name = "MainForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Components of Computers";
            ((System.ComponentModel.ISupportInitialize)(this.imgcomponent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radcpu;
        private System.Windows.Forms.RadioButton radram;
        private System.Windows.Forms.RadioButton radpowersupply;
        private System.Windows.Forms.RadioButton radinput;
        private System.Windows.Forms.RadioButton radoutput;
        private System.Windows.Forms.PictureBox imgcomponent;
        private System.Windows.Forms.TextBox txtinfo;
        private System.Windows.Forms.TextBox txtinstruction;
    }
}

