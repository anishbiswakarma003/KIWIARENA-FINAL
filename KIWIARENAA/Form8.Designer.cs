using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    partial class Form8
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTopHeader;
        private Button btnBack;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;

        private Panel panelFilterBar;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Label lblLocation;
        private ComboBox cmbLocation;
        private CheckBox chkUseDateRange;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Button btnSearch;
        private Button btnReset;

        private Label lblResultsCount;
        private Panel panelNoResults;
        private Label lblNoResultsTitle;
        private Label lblNoResultsHint;

        private FlowLayoutPanel flowMatchResults;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTopHeader = new Panel();
            this.btnBack = new Button();
            this.lblHeaderTitle = new Label();
            this.lblHeaderSubtitle = new Label();

            this.panelFilterBar = new Panel();
            this.lblKeyword = new Label();
            this.txtKeyword = new TextBox();
            this.lblLocation = new Label();
            this.cmbLocation = new ComboBox();
            this.chkUseDateRange = new CheckBox();
            this.dtpFromDate = new DateTimePicker();
            this.dtpToDate = new DateTimePicker();
            this.btnSearch = new Button();
            this.btnReset = new Button();

            this.lblResultsCount = new Label();
            this.panelNoResults = new Panel();
            this.lblNoResultsTitle = new Label();
            this.lblNoResultsHint = new Label();

            this.flowMatchResults = new FlowLayoutPanel();

            this.panelTopHeader.SuspendLayout();
            this.panelFilterBar.SuspendLayout();
            this.panelNoResults.SuspendLayout();
            this.SuspendLayout();

            // panelTopHeader
            this.panelTopHeader.BackColor = Color.FromArgb(11, 19, 43);
            this.panelTopHeader.Controls.Add(this.lblHeaderSubtitle);
            this.panelTopHeader.Controls.Add(this.lblHeaderTitle);
            this.panelTopHeader.Controls.Add(this.btnBack);
            this.panelTopHeader.Dock = DockStyle.Top;
            this.panelTopHeader.Height = 74;

            // btnBack
            this.btnBack.BackColor = Color.FromArgb(30, 46, 90);
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(20, 19);
            this.btnBack.Size = new Size(105, 36);
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;

            // lblHeaderTitle
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Location = new Point(142, 12);
            this.lblHeaderTitle.Text = "Match Search & Date / Venue Filter — KIWIARENA";

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblHeaderSubtitle.Location = new Point(144, 42);
            this.lblHeaderSubtitle.Text = "Search by team name, stadium, or city, and filter upcoming NZ matches by date range or venue";

            // panelFilterBar
            this.panelFilterBar.BackColor = Color.FromArgb(23, 35, 69);
            this.panelFilterBar.Controls.Add(this.btnReset);
            this.panelFilterBar.Controls.Add(this.btnSearch);
            this.panelFilterBar.Controls.Add(this.dtpToDate);
            this.panelFilterBar.Controls.Add(this.dtpFromDate);
            this.panelFilterBar.Controls.Add(this.chkUseDateRange);
            this.panelFilterBar.Controls.Add(this.cmbLocation);
            this.panelFilterBar.Controls.Add(this.lblLocation);
            this.panelFilterBar.Controls.Add(this.txtKeyword);
            this.panelFilterBar.Controls.Add(this.lblKeyword);
            this.panelFilterBar.Location = new Point(22, 90);
            this.panelFilterBar.Size = new Size(1232, 108);

            // lblKeyword
            this.lblKeyword.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblKeyword.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblKeyword.Location = new Point(16, 12);
            this.lblKeyword.Size = new Size(260, 20);
            this.lblKeyword.Text = "Team / Match / Stadium Keyword";

            // txtKeyword
            this.txtKeyword.BackColor = Color.FromArgb(30, 46, 90);
            this.txtKeyword.BorderStyle = BorderStyle.FixedSingle;
            this.txtKeyword.Font = new Font("Segoe UI", 10F);
            this.txtKeyword.ForeColor = Color.White;
            this.txtKeyword.Location = new Point(16, 36);
            this.txtKeyword.Size = new Size(265, 32);

            // lblLocation
            this.lblLocation.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblLocation.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblLocation.Location = new Point(295, 12);
            this.lblLocation.Size = new Size(255, 20);
            this.lblLocation.Text = "Stadium Venue / City";

            // cmbLocation
            this.cmbLocation.BackColor = Color.FromArgb(30, 46, 90);
            this.cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbLocation.FlatStyle = FlatStyle.Flat;
            this.cmbLocation.Font = new Font("Segoe UI", 9.8F);
            this.cmbLocation.ForeColor = Color.White;
            this.cmbLocation.Location = new Point(295, 36);
            this.cmbLocation.Size = new Size(255, 32);

            // chkUseDateRange
            this.chkUseDateRange.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.chkUseDateRange.ForeColor = Color.FromArgb(245, 158, 11);
            this.chkUseDateRange.Location = new Point(568, 12);
            this.chkUseDateRange.Size = new Size(340, 22);
            this.chkUseDateRange.Text = "Filter by Match Date Range (From - To)";

            // dtpFromDate
            this.dtpFromDate.CalendarForeColor = Color.White;
            this.dtpFromDate.CalendarMonthBackground = Color.FromArgb(23, 35, 69);
            this.dtpFromDate.Enabled = false;
            this.dtpFromDate.Font = new Font("Segoe UI", 9.5F);
            this.dtpFromDate.Format = DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new Point(568, 36);
            this.dtpFromDate.Size = new Size(155, 32);

            // dtpToDate
            this.dtpToDate.CalendarForeColor = Color.White;
            this.dtpToDate.CalendarMonthBackground = Color.FromArgb(23, 35, 69);
            this.dtpToDate.Enabled = false;
            this.dtpToDate.Font = new Font("Segoe UI", 9.5F);
            this.dtpToDate.Format = DateTimePickerFormat.Short;
            this.dtpToDate.Location = new Point(735, 36);
            this.dtpToDate.Size = new Size(155, 32);

            // btnSearch
            this.btnSearch.BackColor = Color.FromArgb(240, 84, 35);
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(912, 35);
            this.btnSearch.Size = new Size(145, 34);
            this.btnSearch.Text = "Search Matches";
            this.btnSearch.UseVisualStyleBackColor = false;

            // btnReset
            this.btnReset.BackColor = Color.FromArgb(30, 46, 90);
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = FlatStyle.Flat;
            this.btnReset.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnReset.ForeColor = Color.White;
            this.btnReset.Location = new Point(1068, 35);
            this.btnReset.Size = new Size(145, 34);
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;

            // lblResultsCount
            this.lblResultsCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblResultsCount.ForeColor = Color.White;
            this.lblResultsCount.Location = new Point(22, 210);
            this.lblResultsCount.Size = new Size(1232, 28);
            this.lblResultsCount.Text = "Showing 0 matches";

            // panelNoResults
            this.panelNoResults.BackColor = Color.FromArgb(23, 35, 69);
            this.panelNoResults.Controls.Add(this.lblNoResultsHint);
            this.panelNoResults.Controls.Add(this.lblNoResultsTitle);
            this.panelNoResults.Location = new Point(22, 248);
            this.panelNoResults.Size = new Size(1232, 130);
            this.panelNoResults.Visible = false;

            // lblNoResultsTitle
            this.lblNoResultsTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblNoResultsTitle.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblNoResultsTitle.Location = new Point(22, 24);
            this.lblNoResultsTitle.Size = new Size(1180, 30);
            this.lblNoResultsTitle.Text = "No matching matches found.";

            // lblNoResultsHint
            this.lblNoResultsHint.Font = new Font("Segoe UI", 9.8F);
            this.lblNoResultsHint.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblNoResultsHint.Location = new Point(22, 60);
            this.lblNoResultsHint.Size = new Size(1180, 36);
            this.lblNoResultsHint.Text = "Try another team name, stadium venue, or city, or adjust/disable the date range filter.";

            // flowMatchResults
            this.flowMatchResults.AutoScroll = true;
            this.flowMatchResults.BackColor = Color.Transparent;
            this.flowMatchResults.FlowDirection = FlowDirection.LeftToRight;
            this.flowMatchResults.Location = new Point(22, 246);
            this.flowMatchResults.Size = new Size(1236, 480);
            this.flowMatchResults.WrapContents = true;

            // Form8
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.ClientSize = new Size(1276, 745);
            this.Controls.Add(this.flowMatchResults);
            this.Controls.Add(this.panelNoResults);
            this.Controls.Add(this.lblResultsCount);
            this.Controls.Add(this.panelFilterBar);
            this.Controls.Add(this.panelTopHeader);
            this.MinimumSize = new Size(1120, 660);
            this.Name = "Form8";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KIWIARENA — Search & Filter Matches";

            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.panelFilterBar.ResumeLayout(false);
            this.panelFilterBar.PerformLayout();
            this.panelNoResults.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}