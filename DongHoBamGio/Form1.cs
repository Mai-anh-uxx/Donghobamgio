using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DongHoBamGio
{
    public partial class Form1 : Form
    {
        private Timer timer;
        private TimeSpan elapsedTime;
        private TimeSpan countdownTime;
        private bool isRunning;
        private bool isCountingDown;
        private int lapIndex;

        public Form1()
        {
            InitializeComponent();
            timer = new Timer();
            timer.Interval = 10;
            timer.Tick += timer1_Tick;
            elapsedTime = TimeSpan.Zero;
            isRunning = false;
            isCountingDown = false;
            lapIndex = 1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblTime.Text = "00:00:00.000";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isCountingDown)
            {
                if (countdownTime > TimeSpan.Zero)
                {
                    countdownTime = countdownTime.Add(TimeSpan.FromMilliseconds(-10));
                    lblTime.Text = countdownTime.ToString(@"hh\:mm\:ss\.fff");
                }
                else
                {
                    timer.Stop();
                    MessageBox.Show("Thời gian đã kết thúc!");
                    isCountingDown = false;
                }
            }
            else
            {
                elapsedTime = elapsedTime.Add(TimeSpan.FromMilliseconds(10));
                lblTime.Text = elapsedTime.ToString(@"hh\:mm\:ss\.fff");
            }
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            timer.Start();
            isRunning = true;
            btn_Start.Enabled = false;
            btn_Pause.Enabled = true;
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            timer.Stop();
            isRunning = false;
            isCountingDown = false;
            elapsedTime = TimeSpan.Zero;
            countdownTime = TimeSpan.Zero;
            lblTime.Text = "00:00:00.000";
            listBoxLap.Items.Clear();
            lapIndex = 1;
        }

        private void btn_Lap_Click(object sender, EventArgs e)
        {
            listBoxLap.Items.Add($"Lap {lapIndex++}: {elapsedTime.ToString(@"hh\:mm\:ss\.fff")}");
        }

        private void btn_SetCountDown_Click(object sender, EventArgs e)
        {
            if (!isCountingDown)
            {
                countdownTime = TimeSpan.FromMinutes(10);
                lblTime.Text = countdownTime.ToString(@"hh\:mm\:ss\.fff");
                isCountingDown = true;
                timer.Start();
            }
            else
            {
                timer.Stop();
                isCountingDown = false;
            }
        }

        private void btn_SetCountDown2_Click(object sender, EventArgs e)
        {
            if (!isCountingDown)
            {
                countdownTime = TimeSpan.FromMinutes(5);
                lblTime.Text = countdownTime.ToString(@"hh\:mm\:ss\.fff");
                isCountingDown = true;
                timer.Start();
            }
            else
            {
                timer.Stop();
                isCountingDown = false;
            }
        }

        private void btn_SetCountDown3_Click(object sender, EventArgs e)
        {
            if (!isCountingDown)
            {
                countdownTime = TimeSpan.FromSeconds(90);
                lblTime.Text = countdownTime.ToString(@"hh\:mm\:ss\.fff");
                isCountingDown = true;
                timer.Start();
            }
            else
            {
                timer.Stop();
                isCountingDown = false;
            }
        }

        private void btn_ShutDown_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("shutdown", "/s /f /t 5");
            MessageBox.Show("Máy tính sẽ tắt sau 5 phút.");
        }

        private void btn_CancelShutDown_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("shutdown", "/a");
            MessageBox.Show("Lệnh tắt máy đã được hủy.");
        }

        private void btn_Pause_Click(object sender, EventArgs e)
        {
            timer.Stop();
            isRunning = false;
            btn_Start.Enabled = true;
            btn_Pause.Enabled = false;
        }
    }
}
