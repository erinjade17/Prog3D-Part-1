using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MunicipalServicesApp.Models;


namespace MunicipalServicesApp.Forms
{
    public class ReportIssueForm : Form
    {
        // Inputs
        private TextBox txtLocation;
        private ComboBox cmbCategory;
        private RichTextBox rtbDescription;
        private ListBox lstAttachments;

        // Buttons
        private Button btnAttach;
        private Button btnSubmit;
        private Button btnBack;

        // Engagement UI
        private ProgressBar progress;
        private Label lblEngagement;

        // Internal attachments list
        private readonly List<string> attachments = new List<string>();

        public ReportIssueForm()
        {
            InitializeComponent();
            WireUpEvents();
            UpdateEngagement();
        }

        private void InitializeComponent()
        {
            Text = "Report an Issue";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(720, 560);
            BackColor = Color.White;

            var lblHeader = new Label
            {
                Text = "Help us serve you better — report issues here",
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };

            var lblLocation = new Label { Text = "Location (e.g., Street name, suburb):", AutoSize = true };
            txtLocation = new TextBox { Width = 520 };

            var lblCategory = new Label { Text = "Category:", AutoSize = true };
            cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
            cmbCategory.Items.AddRange(AppState.IssueCategories);
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;

            var lblDescription = new Label { Text = "Description:", AutoSize = true };
            rtbDescription = new RichTextBox { Width = 520, Height = 140 };

            var lblMedia = new Label { Text = "Attachments (images/documents):", AutoSize = true };
            lstAttachments = new ListBox { Width = 520, Height = 90 };
            btnAttach = new Button { Text = "Add Attachments…", Width = 160, Height = 32 };

            btnSubmit = new Button { Text = "Submit", Width = 120, Height = 36, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnBack = new Button { Text = "Back to Main Menu", Width = 160, Height = 32 };

            progress = new ProgressBar { Width = 520, Height = 16, Minimum = 0, Maximum = 100, Value = 0 };
            lblEngagement = new Label { Text = "Let's get started!", AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Italic) };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 10,
                AutoScroll = true
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            void AddRow(Control label, Control field)
            {
                int row = grid.RowCount++;
                grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                grid.Controls.Add(label, 0, row);
                grid.Controls.Add(field, 1, row);
            }

            grid.Controls.Add(lblHeader, 0, 0);
            grid.SetColumnSpan(lblHeader, 2);

            AddRow(lblLocation, txtLocation);
            AddRow(lblCategory, cmbCategory);
            AddRow(lblDescription, rtbDescription);
            AddRow(lblMedia, lstAttachments);

            grid.Controls.Add(btnAttach, 1, grid.RowCount++);

            grid.Controls.Add(progress, 1, grid.RowCount++);
            grid.Controls.Add(lblEngagement, 1, grid.RowCount++);

            var actionPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true };
            actionPanel.Controls.Add(btnBack);
            actionPanel.Controls.Add(btnSubmit);
            grid.Controls.Add(actionPanel, 1, grid.RowCount++);

            Controls.Add(grid);
        }

        private void WireUpEvents()
        {
            txtLocation.TextChanged += (s, e) => UpdateEngagement();
            cmbCategory.SelectedIndexChanged += (s, e) => UpdateEngagement();
            rtbDescription.TextChanged += (s, e) => UpdateEngagement();

            btnAttach.Click += (s, e) => OnAttach();
            btnSubmit.Click += (s, e) => OnSubmit();
            btnBack.Click += (s, e) => Close();
        }

        private void OnAttach()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Select images or documents";
                dlg.Filter = "Images and Documents|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.pdf;*.doc;*.docx;*.xls;*.xlsx|All Files|*.*";
                dlg.Multiselect = true;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    foreach (var path in dlg.FileNames)
                    {
                        try
                        {
                            var fi = new FileInfo(path);
                            if (fi.Exists && fi.Length <= 25 * 1024 * 1024)
                            {
                                attachments.Add(path);
                            }
                        }
                        catch
                        {
                            // ignore errors (locked or inaccessible files)
                        }
                    }
                    RefreshAttachmentList();
                    UpdateEngagement();
                }
            }
        }

        private void RefreshAttachmentList()
        {
            lstAttachments.Items.Clear();
            foreach (var a in attachments)
            {
                lstAttachments.Items.Add(Path.GetFileName(a));
            }
        }

        private void OnSubmit()
        {
            var location = (txtLocation.Text ?? string.Empty).Trim();
            var category = cmbCategory.SelectedItem?.ToString() ?? string.Empty;
            var description = (rtbDescription.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show(this, "Please enter the location of the issue.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show(this, "Please select a category.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.DroppedDown = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(this, "Please provide a brief description.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rtbDescription.Focus();
                return;
            }

            var Issue = new Issue
            {
                Location = location,
                Category = category,
                Description = description,
                AttachmentPaths = attachments.ToList()
            };

            AppState.Issues.Add(Issue);

            MessageBox.Show(this,
                $"Thank you! Your issue has been submitted.\n\nReference: {Issue.Id}\nCategory: {Issue.Category}\nLocation: {Issue.Location}",
                "Submission Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtLocation.Clear();
            rtbDescription.Clear();
            attachments.Clear();
            RefreshAttachmentList();
            UpdateEngagement();
        }

        private void UpdateEngagement()
        {
            int score = 0;
            if (!string.IsNullOrWhiteSpace(txtLocation.Text)) score += 35;
            if (cmbCategory.SelectedItem != null) score += 25;
            if (!string.IsNullOrWhiteSpace(rtbDescription.Text)) score += 30;
            if (attachments.Count > 0) score += 10;

            progress.Value = Math.Max(progress.Minimum, Math.Min(progress.Maximum, score));

            string message;
            if (score < 35) message = "Start by adding the location.";
            else if (score < 60) message = "Great! Choose a category.";
            else if (score < 90) message = "You're nearly there — add a short description.";
            else if (score < 100) message = "Optional: attach a photo or document.";
            else message = "Ready to submit — thank you for helping your community!";

            lblEngagement.Text = message;
        }
    }
}
