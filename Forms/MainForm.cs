using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MunicipalServicesApp.Forms
{
    public class MainForm : Form
    {
        private Button btnReportIssues;
        private Button btnEvents;
        private Button btnStatus;
        private Label lblTitle;
        private ToolTip tip;


        public MainForm()
        {
            InitializeComponent();
        }


        private void InitializeComponent()
        {
            Text = "Municipal Services — Main Menu";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(640, 420);
            BackColor = Color.White;


            tip = new ToolTip();


            lblTitle = new Label
            {
                Text = "Welcome to your Municipal Services",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Height = 80
            };


            btnReportIssues = new Button
            {
                Text = "Report Issues",
                Width = 250,
                Height = 48,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnReportIssues.Click += (s, e) =>
            {
                using (var form = new ReportIssueForm())
                {
                    Hide();
                    form.ShowDialog();
                    Show();
                }
            };


            btnEvents = new Button
            {
                Text = "Local Events & Announcements (Coming Soon)",
                Enabled = false,
                Width = 350,
                Height = 40,
                Font = new Font("Segoe UI", 10)
            };
            tip.SetToolTip(btnEvents, "This feature will be implemented later.");


            btnStatus = new Button
            {
                Text = "Service Request Status (Coming Soon)",
                Enabled = false,
                Width = 350,
                Height = 40,
                Font = new Font("Segoe UI", 10)
            };
            tip.SetToolTip(btnStatus, "This feature will be implemented later.");


            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(20),
            };


            panel.Controls.Add(lblTitle);
            panel.SetFlowBreak(lblTitle, true);


            panel.Controls.Add(btnReportIssues);
            panel.Controls.Add(new Label { Height = 10 });
            panel.Controls.Add(btnEvents);
            panel.Controls.Add(new Label { Height = 6 });
            panel.Controls.Add(btnStatus);


            Controls.Add(panel);
        }
    }
}

