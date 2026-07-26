namespace DongHoBamGio
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblTime = new System.Windows.Forms.Label();
            this.btn_Start = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.btn_Lap = new System.Windows.Forms.Button();
            this.btn_SetCountDown = new System.Windows.Forms.Button();
            this.listBoxLap = new System.Windows.Forms.ListBox();
            this.btn_SetCountDown2 = new System.Windows.Forms.Button();
            this.btn_SetCountDown3 = new System.Windows.Forms.Button();
            this.btn_ShutDown = new System.Windows.Forms.Button();
            this.btn_CancelShutDown = new System.Windows.Forms.Button();
            this.btn_Pause = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Tahoma", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.Black;
            this.lblTime.Location = new System.Drawing.Point(54, 48);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(372, 83);
            this.lblTime.TabIndex = 0;
            this.lblTime.Text = "00:00:00.000";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTime.Click += new System.EventHandler(this.lblTime_Click);
            // 
            // btn_Start
            // 
            this.btn_Start.BackColor = System.Drawing.Color.Transparent;
            this.btn_Start.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Start.FlatAppearance.BorderSize = 0;
            this.btn_Start.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Start.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Start.ForeColor = System.Drawing.Color.Black;
            this.btn_Start.Image = ((System.Drawing.Image)(resources.GetObject("btn_Start.Image")));
            this.btn_Start.Location = new System.Drawing.Point(70, 161);
            this.btn_Start.Name = "btn_Start";
            this.btn_Start.Size = new System.Drawing.Size(72, 57);
            this.btn_Start.TabIndex = 1;
            this.btn_Start.UseVisualStyleBackColor = false;
            this.btn_Start.Click += new System.EventHandler(this.btn_Start_Click);
            // 
            // btn_Reset
            // 
            this.btn_Reset.BackColor = System.Drawing.Color.Transparent;
            this.btn_Reset.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Reset.FlatAppearance.BorderSize = 0;
            this.btn_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Reset.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Reset.ForeColor = System.Drawing.Color.Black;
            this.btn_Reset.Image = ((System.Drawing.Image)(resources.GetObject("btn_Reset.Image")));
            this.btn_Reset.Location = new System.Drawing.Point(256, 153);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(74, 65);
            this.btn_Reset.TabIndex = 1;
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // btn_Lap
            // 
            this.btn_Lap.BackColor = System.Drawing.Color.Transparent;
            this.btn_Lap.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Lap.FlatAppearance.BorderSize = 0;
            this.btn_Lap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Lap.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Lap.ForeColor = System.Drawing.Color.Black;
            this.btn_Lap.Image = ((System.Drawing.Image)(resources.GetObject("btn_Lap.Image")));
            this.btn_Lap.Location = new System.Drawing.Point(383, 162);
            this.btn_Lap.Name = "btn_Lap";
            this.btn_Lap.Size = new System.Drawing.Size(69, 54);
            this.btn_Lap.TabIndex = 1;
            this.btn_Lap.UseVisualStyleBackColor = false;
            this.btn_Lap.Click += new System.EventHandler(this.btn_Lap_Click);
            // 
            // btn_SetCountDown
            // 
            this.btn_SetCountDown.BackColor = System.Drawing.Color.Transparent;
            this.btn_SetCountDown.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_SetCountDown.FlatAppearance.BorderSize = 0;
            this.btn_SetCountDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SetCountDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SetCountDown.ForeColor = System.Drawing.Color.Black;
            this.btn_SetCountDown.Location = new System.Drawing.Point(41, 247);
            this.btn_SetCountDown.Name = "btn_SetCountDown";
            this.btn_SetCountDown.Size = new System.Drawing.Size(156, 38);
            this.btn_SetCountDown.TabIndex = 1;
            this.btn_SetCountDown.Text = "Set CD 10m";
            this.btn_SetCountDown.UseVisualStyleBackColor = false;
            this.btn_SetCountDown.Click += new System.EventHandler(this.btn_SetCountDown_Click);
            // 
            // listBoxLap
            // 
            this.listBoxLap.BackColor = System.Drawing.Color.White;
            this.listBoxLap.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxLap.ForeColor = System.Drawing.Color.Black;
            this.listBoxLap.FormattingEnabled = true;
            this.listBoxLap.ItemHeight = 24;
            this.listBoxLap.Location = new System.Drawing.Point(535, 48);
            this.listBoxLap.Name = "listBoxLap";
            this.listBoxLap.Size = new System.Drawing.Size(223, 268);
            this.listBoxLap.TabIndex = 2;
            // 
            // btn_SetCountDown2
            // 
            this.btn_SetCountDown2.FlatAppearance.BorderSize = 0;
            this.btn_SetCountDown2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SetCountDown2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SetCountDown2.ForeColor = System.Drawing.Color.Black;
            this.btn_SetCountDown2.Location = new System.Drawing.Point(203, 247);
            this.btn_SetCountDown2.Name = "btn_SetCountDown2";
            this.btn_SetCountDown2.Size = new System.Drawing.Size(144, 38);
            this.btn_SetCountDown2.TabIndex = 3;
            this.btn_SetCountDown2.Text = "Set CD 5m";
            this.btn_SetCountDown2.UseVisualStyleBackColor = true;
            this.btn_SetCountDown2.Click += new System.EventHandler(this.btn_SetCountDown2_Click);
            // 
            // btn_SetCountDown3
            // 
            this.btn_SetCountDown3.BackColor = System.Drawing.Color.Transparent;
            this.btn_SetCountDown3.FlatAppearance.BorderSize = 0;
            this.btn_SetCountDown3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SetCountDown3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SetCountDown3.ForeColor = System.Drawing.Color.Black;
            this.btn_SetCountDown3.Location = new System.Drawing.Point(369, 247);
            this.btn_SetCountDown3.Name = "btn_SetCountDown3";
            this.btn_SetCountDown3.Size = new System.Drawing.Size(160, 44);
            this.btn_SetCountDown3.TabIndex = 4;
            this.btn_SetCountDown3.Text = "Set CD 90s";
            this.btn_SetCountDown3.UseVisualStyleBackColor = false;
            this.btn_SetCountDown3.Click += new System.EventHandler(this.btn_SetCountDown3_Click);
            // 
            // btn_ShutDown
            // 
            this.btn_ShutDown.BackColor = System.Drawing.Color.Transparent;
            this.btn_ShutDown.FlatAppearance.BorderSize = 0;
            this.btn_ShutDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ShutDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ShutDown.ForeColor = System.Drawing.Color.Black;
            this.btn_ShutDown.Location = new System.Drawing.Point(70, 312);
            this.btn_ShutDown.Name = "btn_ShutDown";
            this.btn_ShutDown.Size = new System.Drawing.Size(194, 38);
            this.btn_ShutDown.TabIndex = 5;
            this.btn_ShutDown.Text = "Set Shut Down";
            this.btn_ShutDown.UseVisualStyleBackColor = false;
            this.btn_ShutDown.Click += new System.EventHandler(this.btn_ShutDown_Click);
            // 
            // btn_CancelShutDown
            // 
            this.btn_CancelShutDown.FlatAppearance.BorderSize = 0;
            this.btn_CancelShutDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CancelShutDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CancelShutDown.ForeColor = System.Drawing.Color.Black;
            this.btn_CancelShutDown.Location = new System.Drawing.Point(298, 312);
            this.btn_CancelShutDown.Name = "btn_CancelShutDown";
            this.btn_CancelShutDown.Size = new System.Drawing.Size(141, 38);
            this.btn_CancelShutDown.TabIndex = 6;
            this.btn_CancelShutDown.Text = "Cancel SD";
            this.btn_CancelShutDown.UseVisualStyleBackColor = true;
            this.btn_CancelShutDown.Click += new System.EventHandler(this.btn_CancelShutDown_Click);
            // 
            // btn_Pause
            // 
            this.btn_Pause.BackColor = System.Drawing.Color.Transparent;
            this.btn_Pause.FlatAppearance.BorderSize = 0;
            this.btn_Pause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Pause.Image = ((System.Drawing.Image)(resources.GetObject("btn_Pause.Image")));
            this.btn_Pause.Location = new System.Drawing.Point(169, 166);
            this.btn_Pause.Name = "btn_Pause";
            this.btn_Pause.Size = new System.Drawing.Size(49, 45);
            this.btn_Pause.TabIndex = 7;
            this.btn_Pause.UseVisualStyleBackColor = false;
            this.btn_Pause.Click += new System.EventHandler(this.btn_Pause_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(772, 377);
            this.Controls.Add(this.btn_Pause);
            this.Controls.Add(this.btn_CancelShutDown);
            this.Controls.Add(this.btn_ShutDown);
            this.Controls.Add(this.btn_SetCountDown3);
            this.Controls.Add(this.btn_SetCountDown2);
            this.Controls.Add(this.listBoxLap);
            this.Controls.Add(this.btn_SetCountDown);
            this.Controls.Add(this.btn_Lap);
            this.Controls.Add(this.btn_Reset);
            this.Controls.Add(this.btn_Start);
            this.Controls.Add(this.lblTime);
            this.ForeColor = System.Drawing.Color.Transparent;
            this.Name = "Form1";
            this.Text = "Đồng hồ bấm giờ đếm ngược";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btn_Start;
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.Button btn_Lap;
        private System.Windows.Forms.Button btn_SetCountDown;
        private System.Windows.Forms.ListBox listBoxLap;
        private System.Windows.Forms.Button btn_SetCountDown2;
        private System.Windows.Forms.Button btn_SetCountDown3;
        private System.Windows.Forms.Button btn_ShutDown;
        private System.Windows.Forms.Button btn_CancelShutDown;
        private System.Windows.Forms.Button btn_Pause;
    }
}

