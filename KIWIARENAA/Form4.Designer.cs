using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTopHeader;
        private Button btnBack;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;

        private Panel panelMatchDetails;
        private Label lblMatchTitle;
        private Label lblMatchTeams;
        private Label lblMatchMeta;
        private Label lblMatchPlayer;
        private Label lblBaseRate;

        private Panel panelStadiumMap;
        private Label lblMapHeading;
        private Panel panelPitch;
        private Button btnZoneGeneralStand;
        private Button btnZoneVipBox;
        private Button btnZoneNorthStand;

        private Panel panelZoneBooking;
        private Label lblBookingHeading;
        private Label lblSelectedZone;
        private Label lblZoneCapacity;
        private Label lblZoneRate;
        private Label lblQuantityLabel;
        private NumericUpDown numQuantity;
        private Label lblTotalPrice;
        private Button btnConfirmSelection;
        private Label lblStatusMessage;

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

            this.panelMatchDetails = new Panel();
            this.lblMatchTitle = new Label();
            this.lblMatchTeams = new Label();
            this.lblMatchMeta = new Label();
            this.lblMatchPlayer = new Label();
            this.lblBaseRate = new Label();

            this.panelStadiumMap = new Panel();
            this.lblMapHeading = new Label();
            this.panelPitch = new Panel();
            this.btnZoneGeneralStand = new Button();
            this.btnZoneVipBox = new Button();
            this.btnZoneNorthStand = new Button();

            this.panelZoneBooking = new Panel();
            this.lblBookingHeading = new Label();
            this.lblSelectedZone = new Label();
            this.lblZoneCapacity = new Label();
            this.lblZoneRate = new Label();
            this.lblQuantityLabel = new Label();
            this.numQuantity = new NumericUpDown();
            this.lblTotalPrice = new Label();
            this.btnConfirmSelection = new Button();
            this.lblStatusMessage = new Label();

            this.panelTopHeader.SuspendLayout();
            this.panelMatchDetails.SuspendLayout();
            this.panelStadiumMap.SuspendLayout();
            this.panelZoneBooking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();

            // panelTopHeader
            this.panelTopHeader.BackColor = Color.FromArgb(11, 19, 43);
            this.panelTopHeader.Controls.Add(this.lblHeaderSubtitle);
            this.panelTopHeader.Controls.Add(this.lblHeaderTitle);
            this.panelTopHeader.Controls.Add(this.btnBack);
            this.panelTopHeader.Dock = DockStyle.Top;
            this.panelTopHeader.Height = 76;

            // btnBack
            this.btnBack.BackColor = Color.FromArgb(30, 46, 90);
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(20, 20);
            this.btnBack.Size = new Size(105, 36);
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;

            // lblHeaderTitle
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Location = new Point(142, 13);
            this.lblHeaderTitle.Text = "Match Details & Stadium Seating";

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblHeaderSubtitle.Location = new Point(144, 43);
            this.lblHeaderSubtitle.Text = "Select a seating zone (General Stand / VIP Box), check capacity & ticket rates, and choose quantity";

            // panelMatchDetails
            this.panelMatchDetails.BackColor = Color.FromArgb(23, 35, 69);
            this.panelMatchDetails.Controls.Add(this.lblBaseRate);
            this.panelMatchDetails.Controls.Add(this.lblMatchPlayer);
            this.panelMatchDetails.Controls.Add(this.lblMatchMeta);
            this.panelMatchDetails.Controls.Add(this.lblMatchTeams);
            this.panelMatchDetails.Controls.Add(this.lblMatchTitle);
            this.panelMatchDetails.Location = new Point(22, 96);
            this.panelMatchDetails.Size = new Size(1230, 148);

            // lblMatchTitle
            this.lblMatchTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblMatchTitle.ForeColor = Color.White;
            this.lblMatchTitle.Location = new Point(20, 14);
            this.lblMatchTitle.Size = new Size(860, 32);
            this.lblMatchTitle.Text = "Super Rugby Pacific Opener";

            // lblMatchTeams
            this.lblMatchTeams.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMatchTeams.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblMatchTeams.Location = new Point(20, 48);
            this.lblMatchTeams.Size = new Size(860, 26);
            this.lblMatchTeams.Text = "Blues vs Crusaders  •  Rugby Union";

            // lblMatchMeta
            this.lblMatchMeta.Font = new Font("Segoe UI", 9.5F);
            this.lblMatchMeta.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblMatchMeta.Location = new Point(20, 78);
            this.lblMatchMeta.Size = new Size(860, 24);
            this.lblMatchMeta.Text = "Venue: Eden Park, Auckland  |  Date: 2026-03-06  |  Kick-off: 19:05";

            // lblMatchPlayer
            this.lblMatchPlayer.Font = new Font("Segoe UI", 9.5F);
            this.lblMatchPlayer.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblMatchPlayer.Location = new Point(20, 106);
            this.lblMatchPlayer.Size = new Size(860, 24);
            this.lblMatchPlayer.Text = "Highlight Player: Beauden Barrett";

            // lblBaseRate
            this.lblBaseRate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBaseRate.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblBaseRate.Location = new Point(900, 52);
            this.lblBaseRate.Size = new Size(305, 42);
            this.lblBaseRate.Text = "Standard Rate: $49.00 NZD";
            this.lblBaseRate.TextAlign = ContentAlignment.MiddleRight;

            // panelStadiumMap
            this.panelStadiumMap.BackColor = Color.FromArgb(23, 35, 69);
            this.panelStadiumMap.Controls.Add(this.btnZoneNorthStand);
            this.panelStadiumMap.Controls.Add(this.btnZoneVipBox);
            this.panelStadiumMap.Controls.Add(this.btnZoneGeneralStand);
            this.panelStadiumMap.Controls.Add(this.panelPitch);
            this.panelStadiumMap.Controls.Add(this.lblMapHeading);
            this.panelStadiumMap.Location = new Point(22, 264);
            this.panelStadiumMap.Size = new Size(760, 455);

            // lblMapHeading
            this.lblMapHeading.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblMapHeading.ForeColor = Color.White;
            this.lblMapHeading.Location = new Point(20, 16);
            this.lblMapHeading.Size = new Size(710, 28);
            this.lblMapHeading.Text = "Stadium Seating Map (Click a Zone)";

            // btnZoneNorthStand
            this.btnZoneNorthStand.BackColor = Color.FromArgb(30, 46, 90);
            this.btnZoneNorthStand.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            this.btnZoneNorthStand.FlatAppearance.BorderSize = 2;
            this.btnZoneNorthStand.FlatStyle = FlatStyle.Flat;
            this.btnZoneNorthStand.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnZoneNorthStand.ForeColor = Color.White;
            this.btnZoneNorthStand.Location = new Point(95, 56);
            this.btnZoneNorthStand.Size = new Size(570, 56);
            this.btnZoneNorthStand.Text = "NORTH PAVILION  (1.15x Rate)";
            this.btnZoneNorthStand.UseVisualStyleBackColor = false;

            // panelPitch
            this.panelPitch.BackColor = Color.FromArgb(20, 83, 45);
            this.panelPitch.Location = new Point(165, 130);
            this.panelPitch.Size = new Size(430, 185);

            // btnZoneGeneralStand
            this.btnZoneGeneralStand.BackColor = Color.FromArgb(240, 84, 35);
            this.btnZoneGeneralStand.FlatAppearance.BorderColor = Color.White;
            this.btnZoneGeneralStand.FlatAppearance.BorderSize = 2;
            this.btnZoneGeneralStand.FlatStyle = FlatStyle.Flat;
            this.btnZoneGeneralStand.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnZoneGeneralStand.ForeColor = Color.White;
            this.btnZoneGeneralStand.Location = new Point(95, 332);
            this.btnZoneGeneralStand.Size = new Size(275, 96);
            this.btnZoneGeneralStand.Text = "GENERAL STAND\nClick to Select";
            this.btnZoneGeneralStand.UseVisualStyleBackColor = false;

            // btnZoneVipBox
            this.btnZoneVipBox.BackColor = Color.FromArgb(30, 46, 90);
            this.btnZoneVipBox.FlatAppearance.BorderColor = Color.FromArgb(245, 158, 11);
            this.btnZoneVipBox.FlatAppearance.BorderSize = 2;
            this.btnZoneVipBox.FlatStyle = FlatStyle.Flat;
            this.btnZoneVipBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnZoneVipBox.ForeColor = Color.FromArgb(245, 158, 11);
            this.btnZoneVipBox.Location = new Point(390, 332);
            this.btnZoneVipBox.Size = new Size(275, 96);
            this.btnZoneVipBox.Text = "VIP BOX\nClick to Select";
            this.btnZoneVipBox.UseVisualStyleBackColor = false;

            // panelZoneBooking
            this.panelZoneBooking.BackColor = Color.FromArgb(23, 35, 69);
            this.panelZoneBooking.Controls.Add(this.lblStatusMessage);
            this.panelZoneBooking.Controls.Add(this.btnConfirmSelection);
            this.panelZoneBooking.Controls.Add(this.lblTotalPrice);
            this.panelZoneBooking.Controls.Add(this.numQuantity);
            this.panelZoneBooking.Controls.Add(this.lblQuantityLabel);
            this.panelZoneBooking.Controls.Add(this.lblZoneRate);
            this.panelZoneBooking.Controls.Add(this.lblZoneCapacity);
            this.panelZoneBooking.Controls.Add(this.lblSelectedZone);
            this.panelZoneBooking.Controls.Add(this.lblBookingHeading);
            this.panelZoneBooking.Location = new Point(802, 264);
            this.panelZoneBooking.Size = new Size(450, 455);

            // lblBookingHeading
            this.lblBookingHeading.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblBookingHeading.ForeColor = Color.White;
            this.lblBookingHeading.Location = new Point(22, 16);
            this.lblBookingHeading.Size = new Size(405, 28);
            this.lblBookingHeading.Text = "Zone Capacity, Rate & Quantity";

            // lblSelectedZone
            this.lblSelectedZone.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSelectedZone.ForeColor = Color.FromArgb(240, 84, 35);
            this.lblSelectedZone.Location = new Point(22, 62);
            this.lblSelectedZone.Size = new Size(405, 28);
            this.lblSelectedZone.Text = "Selected Zone: General Stand";

            // lblZoneCapacity
            this.lblZoneCapacity.Font = new Font("Segoe UI", 10F);
            this.lblZoneCapacity.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblZoneCapacity.Location = new Point(22, 98);
            this.lblZoneCapacity.Size = new Size(405, 26);
            this.lblZoneCapacity.Text = "Available Seats: 420 / 500";

            // lblZoneRate
            this.lblZoneRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblZoneRate.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblZoneRate.Location = new Point(22, 130);
            this.lblZoneRate.Size = new Size(405, 26);
            this.lblZoneRate.Text = "Zone Ticket Price: $49.00 NZD each";

            // lblQuantityLabel
            this.lblQuantityLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblQuantityLabel.ForeColor = Color.White;
            this.lblQuantityLabel.Location = new Point(22, 178);
            this.lblQuantityLabel.Size = new Size(170, 30);
            this.lblQuantityLabel.Text = "Ticket Quantity:";

            // numQuantity
            this.numQuantity.BackColor = Color.FromArgb(30, 46, 90);
            this.numQuantity.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.numQuantity.ForeColor = Color.White;
            this.numQuantity.Location = new Point(200, 176);
            this.numQuantity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Size = new Size(100, 32);
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblTotalPrice
            this.lblTotalPrice.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTotalPrice.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblTotalPrice.Location = new Point(22, 228);
            this.lblTotalPrice.Size = new Size(405, 32);
            this.lblTotalPrice.Text = "Total: $49.00 NZD";

            // btnConfirmSelection
            this.btnConfirmSelection.BackColor = Color.FromArgb(240, 84, 35);
            this.btnConfirmSelection.FlatAppearance.BorderSize = 0;
            this.btnConfirmSelection.FlatStyle = FlatStyle.Flat;
            this.btnConfirmSelection.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnConfirmSelection.ForeColor = Color.White;
            this.btnConfirmSelection.Location = new Point(22, 276);
            this.btnConfirmSelection.Size = new Size(405, 44);
            this.btnConfirmSelection.Text = "Confirm Seat Selection";
            this.btnConfirmSelection.UseVisualStyleBackColor = false;

            // lblStatusMessage
            this.lblStatusMessage.Font = new Font("Segoe UI", 9.2F);
            this.lblStatusMessage.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblStatusMessage.Location = new Point(22, 334);
            this.lblStatusMessage.Size = new Size(405, 95);
            this.lblStatusMessage.Text = "";

            // Form4
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.ClientSize = new Size(1276, 745);
            this.Controls.Add(this.panelZoneBooking);
            this.Controls.Add(this.panelStadiumMap);
            this.Controls.Add(this.panelMatchDetails);
            this.Controls.Add(this.panelTopHeader);
            this.MinimumSize = new Size(1080, 680);
            this.Name = "Form4";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KIWIARENA — Match Details & Seating";

            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.panelMatchDetails.ResumeLayout(false);
            this.panelStadiumMap.ResumeLayout(false);
            this.panelZoneBooking.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
        }
    }
}