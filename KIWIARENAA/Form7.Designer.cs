using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    partial class Form7
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTopHeader;
        private Button btnBack;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblConfirmedBadge;

        private Panel panelConfirmationCard;
        private Label lblConfirmHeading;
        private Label lblBookingRefLabel;
        private Label lblBookingRefValue;
        private Label lblMatchTitleValue;
        private Label lblMatchTeamsValue;
        private Label lblVenueDateValue;
        private Label lblSeatingZoneValue;
        private Label lblQuantityPaidValue;
        private Label lblHolderAccountValue;
        private Button btnSaveToProfile;
        private Button btnDownloadQr;

        private Panel panelQrCard;
        private Label lblQrHeading;
        private PictureBox picQrCode;
        private Label lblQrCaption;
        private Label lblGateInstruction;

        private Panel panelProfileTicketsCard;
        private Label lblProfileTicketsHeading;
        private Label lblProfileHolderSummary;
        private FlowLayoutPanel flowIssuedTickets;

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
            this.lblConfirmedBadge = new Label();

            this.panelConfirmationCard = new Panel();
            this.lblConfirmHeading = new Label();
            this.lblBookingRefLabel = new Label();
            this.lblBookingRefValue = new Label();
            this.lblMatchTitleValue = new Label();
            this.lblMatchTeamsValue = new Label();
            this.lblVenueDateValue = new Label();
            this.lblSeatingZoneValue = new Label();
            this.lblQuantityPaidValue = new Label();
            this.lblHolderAccountValue = new Label();
            this.btnSaveToProfile = new Button();
            this.btnDownloadQr = new Button();

            this.panelQrCard = new Panel();
            this.lblQrHeading = new Label();
            this.picQrCode = new PictureBox();
            this.lblQrCaption = new Label();
            this.lblGateInstruction = new Label();

            this.panelProfileTicketsCard = new Panel();
            this.lblProfileTicketsHeading = new Label();
            this.lblProfileHolderSummary = new Label();
            this.flowIssuedTickets = new FlowLayoutPanel();

            this.panelTopHeader.SuspendLayout();
            this.panelConfirmationCard.SuspendLayout();
            this.panelQrCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQrCode)).BeginInit();
            this.panelProfileTicketsCard.SuspendLayout();
            this.SuspendLayout();

            // panelTopHeader
            this.panelTopHeader.BackColor = Color.FromArgb(11, 19, 43);
            this.panelTopHeader.Controls.Add(this.lblConfirmedBadge);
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
            this.lblHeaderTitle.Text = "Order Confirmation & Digital Ticket — KIWIARENA";

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblHeaderSubtitle.Location = new Point(144, 43);
            this.lblHeaderSubtitle.Text = "Booking reference, generated stadium entry QR code, and issued profile tickets";

            // lblConfirmedBadge
            this.lblConfirmedBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblConfirmedBadge.BackColor = Color.FromArgb(20, 83, 45);
            this.lblConfirmedBadge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblConfirmedBadge.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblConfirmedBadge.Location = new Point(1062, 20);
            this.lblConfirmedBadge.Size = new Size(192, 36);
            this.lblConfirmedBadge.Text = "✓ BOOKING CONFIRMED";
            this.lblConfirmedBadge.TextAlign = ContentAlignment.MiddleCenter;

            // panelConfirmationCard
            this.panelConfirmationCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelConfirmationCard.Controls.Add(this.btnDownloadQr);
            this.panelConfirmationCard.Controls.Add(this.btnSaveToProfile);
            this.panelConfirmationCard.Controls.Add(this.lblHolderAccountValue);
            this.panelConfirmationCard.Controls.Add(this.lblQuantityPaidValue);
            this.panelConfirmationCard.Controls.Add(this.lblSeatingZoneValue);
            this.panelConfirmationCard.Controls.Add(this.lblVenueDateValue);
            this.panelConfirmationCard.Controls.Add(this.lblMatchTeamsValue);
            this.panelConfirmationCard.Controls.Add(this.lblMatchTitleValue);
            this.panelConfirmationCard.Controls.Add(this.lblBookingRefValue);
            this.panelConfirmationCard.Controls.Add(this.lblBookingRefLabel);
            this.panelConfirmationCard.Controls.Add(this.lblConfirmHeading);
            this.panelConfirmationCard.Location = new Point(22, 94);
            this.panelConfirmationCard.Size = new Size(760, 385);

            // lblConfirmHeading
            this.lblConfirmHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblConfirmHeading.ForeColor = Color.White;
            this.lblConfirmHeading.Location = new Point(22, 16);
            this.lblConfirmHeading.Size = new Size(420, 28);
            this.lblConfirmHeading.Text = "Order Confirmation Summary";

            // lblBookingRefLabel
            this.lblBookingRefLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBookingRefLabel.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblBookingRefLabel.Location = new Point(460, 14);
            this.lblBookingRefLabel.Size = new Size(275, 20);
            this.lblBookingRefLabel.Text = "BOOKING REFERENCE";
            this.lblBookingRefLabel.TextAlign = ContentAlignment.MiddleRight;

            // lblBookingRefValue
            this.lblBookingRefValue.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblBookingRefValue.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblBookingRefValue.Location = new Point(460, 34);
            this.lblBookingRefValue.Size = new Size(275, 28);
            this.lblBookingRefValue.Text = "TXN-8F4A21C9";
            this.lblBookingRefValue.TextAlign = ContentAlignment.MiddleRight;

            // lblMatchTitleValue
            this.lblMatchTitleValue.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblMatchTitleValue.ForeColor = Color.White;
            this.lblMatchTitleValue.Location = new Point(22, 68);
            this.lblMatchTitleValue.Size = new Size(710, 30);
            this.lblMatchTitleValue.Text = "Super Rugby Pacific Opener";

            // lblMatchTeamsValue
            this.lblMatchTeamsValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMatchTeamsValue.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblMatchTeamsValue.Location = new Point(22, 102);
            this.lblMatchTeamsValue.Size = new Size(710, 26);
            this.lblMatchTeamsValue.Text = "Blues vs Crusaders  •  Rugby Union";

            // lblVenueDateValue
            this.lblVenueDateValue.Font = new Font("Segoe UI", 10F);
            this.lblVenueDateValue.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblVenueDateValue.Location = new Point(22, 138);
            this.lblVenueDateValue.Size = new Size(710, 26);
            this.lblVenueDateValue.Text = "Venue: Eden Park, Auckland  |  Date: 2026-03-06  |  Kick-off: 19:05";

            // lblSeatingZoneValue
            this.lblSeatingZoneValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblSeatingZoneValue.ForeColor = Color.FromArgb(240, 84, 35);
            this.lblSeatingZoneValue.Location = new Point(22, 174);
            this.lblSeatingZoneValue.Size = new Size(710, 26);
            this.lblSeatingZoneValue.Text = "Seating Zone: General Stand (Gate A Entry)";

            // lblQuantityPaidValue
            this.lblQuantityPaidValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblQuantityPaidValue.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblQuantityPaidValue.Location = new Point(22, 208);
            this.lblQuantityPaidValue.Size = new Size(710, 26);
            this.lblQuantityPaidValue.Text = "Tickets Issued: 2  •  Total Paid: $75.71 NZD";

            // lblHolderAccountValue
            this.lblHolderAccountValue.Font = new Font("Segoe UI", 9.8F);
            this.lblHolderAccountValue.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblHolderAccountValue.Location = new Point(22, 244);
            this.lblHolderAccountValue.Size = new Size(710, 26);
            this.lblHolderAccountValue.Text = "Account Holder: Kiwi Fan (fan@kiwiarena.co.nz)";

            // btnSaveToProfile
            this.btnSaveToProfile.BackColor = Color.FromArgb(240, 84, 35);
            this.btnSaveToProfile.FlatAppearance.BorderSize = 0;
            this.btnSaveToProfile.FlatStyle = FlatStyle.Flat;
            this.btnSaveToProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSaveToProfile.ForeColor = Color.White;
            this.btnSaveToProfile.Location = new Point(22, 304);
            this.btnSaveToProfile.Size = new Size(345, 46);
            this.btnSaveToProfile.Text = "Save Ticket to Profile Account";
            this.btnSaveToProfile.UseVisualStyleBackColor = false;

            // btnDownloadQr
            this.btnDownloadQr.BackColor = Color.FromArgb(30, 46, 90);
            this.btnDownloadQr.FlatAppearance.BorderSize = 0;
            this.btnDownloadQr.FlatStyle = FlatStyle.Flat;
            this.btnDownloadQr.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnDownloadQr.ForeColor = Color.White;
            this.btnDownloadQr.Location = new Point(385, 304);
            this.btnDownloadQr.Size = new Size(350, 46);
            this.btnDownloadQr.Text = "Save Digital QR Pass (PNG)";
            this.btnDownloadQr.UseVisualStyleBackColor = false;

            // panelQrCard
            this.panelQrCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelQrCard.Controls.Add(this.lblGateInstruction);
            this.panelQrCard.Controls.Add(this.lblQrCaption);
            this.panelQrCard.Controls.Add(this.picQrCode);
            this.panelQrCard.Controls.Add(this.lblQrHeading);
            this.panelQrCard.Location = new Point(802, 94);
            this.panelQrCard.Size = new Size(452, 385);

            // lblQrHeading
            this.lblQrHeading.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblQrHeading.ForeColor = Color.White;
            this.lblQrHeading.Location = new Point(20, 16);
            this.lblQrHeading.Size = new Size(412, 28);
            this.lblQrHeading.Text = "Stadium Entry Digital QR Pass";
            this.lblQrHeading.TextAlign = ContentAlignment.MiddleCenter;

            // picQrCode
            this.picQrCode.BackColor = Color.White;
            this.picQrCode.Location = new Point(121, 56);
            this.picQrCode.Size = new Size(210, 210);
            this.picQrCode.SizeMode = PictureBoxSizeMode.Zoom;

            // lblQrCaption
            this.lblQrCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblQrCaption.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblQrCaption.Location = new Point(20, 278);
            this.lblQrCaption.Size = new Size(412, 26);
            this.lblQrCaption.Text = "PASS ID: TXN-8F4A21C9";
            this.lblQrCaption.TextAlign = ContentAlignment.MiddleCenter;

            // lblGateInstruction
            this.lblGateInstruction.Font = new Font("Segoe UI", 9F);
            this.lblGateInstruction.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblGateInstruction.Location = new Point(24, 310);
            this.lblGateInstruction.Size = new Size(404, 52);
            this.lblGateInstruction.Text = "Present this QR code at the KIWIARENA stadium scanner for instant entry.";
            this.lblGateInstruction.TextAlign = ContentAlignment.MiddleCenter;

            // panelProfileTicketsCard
            this.panelProfileTicketsCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelProfileTicketsCard.Controls.Add(this.flowIssuedTickets);
            this.panelProfileTicketsCard.Controls.Add(this.lblProfileHolderSummary);
            this.panelProfileTicketsCard.Controls.Add(this.lblProfileTicketsHeading);
            this.panelProfileTicketsCard.Location = new Point(22, 496);
            this.panelProfileTicketsCard.Size = new Size(1232, 232);

            // lblProfileTicketsHeading
            this.lblProfileTicketsHeading.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblProfileTicketsHeading.ForeColor = Color.White;
            this.lblProfileTicketsHeading.Location = new Point(22, 14);
            this.lblProfileTicketsHeading.Size = new Size(650, 28);
            this.lblProfileTicketsHeading.Text = "My Profile Account — Issued Digital Tickets";

            // lblProfileHolderSummary
            this.lblProfileHolderSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblProfileHolderSummary.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblProfileHolderSummary.Location = new Point(700, 16);
            this.lblProfileHolderSummary.Size = new Size(508, 26);
            this.lblProfileHolderSummary.Text = "Profile: Kiwi Fan • 1 Issued Digital Pass";
            this.lblProfileHolderSummary.TextAlign = ContentAlignment.MiddleRight;

            // flowIssuedTickets
            this.flowIssuedTickets.AutoScroll = true;
            this.flowIssuedTickets.BackColor = Color.Transparent;
            this.flowIssuedTickets.FlowDirection = FlowDirection.LeftToRight;
            this.flowIssuedTickets.Location = new Point(22, 50);
            this.flowIssuedTickets.Size = new Size(1188, 168);
            this.flowIssuedTickets.WrapContents = false;

            // Form7
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.ClientSize = new Size(1276, 745);
            this.Controls.Add(this.panelProfileTicketsCard);
            this.Controls.Add(this.panelQrCard);
            this.Controls.Add(this.panelConfirmationCard);
            this.Controls.Add(this.panelTopHeader);
            this.MinimumSize = new Size(1120, 680);
            this.Name = "Form7";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KIWIARENA — Order Confirmation & Digital Ticket";

            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.panelConfirmationCard.ResumeLayout(false);
            this.panelQrCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picQrCode)).EndInit();
            this.panelProfileTicketsCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}