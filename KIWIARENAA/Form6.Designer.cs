using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    partial class Form6
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTopHeader;
        private Button btnBack;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;

        private Panel panelPaymentCard;
        private Label lblPaymentHeading;
        private Label lblCardBrandBadge;

        private Label lblCardholderName;
        private TextBox txtCardholderName;

        private Label lblCardNumber;
        private TextBox txtCardNumber;

        private Label lblExpiryDate;
        private TextBox txtExpiryDate;

        private Label lblCvv;
        private TextBox txtCvv;

        private Panel panelErrorBanner;
        private Label lblValidationError;

        private Button btnSubmitPayment;
        private Button btnResetForm;

        private Panel panelSummaryCard;
        private Label lblSummaryHeading;
        private Label lblOrderItemsSummary;
        private Label lblSubtotalLine;
        private Label lblDiscountLine;
        private Label lblFeeLine;
        private Label lblFinalTotalLine;

        private Panel panelInventoryCard;
        private Label lblInventoryHeading;
        private Label lblZoneInventoryLine;
        private Label lblStadiumInventoryLine;
        private Label lblReceiptLine;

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

            this.panelPaymentCard = new Panel();
            this.lblPaymentHeading = new Label();
            this.lblCardBrandBadge = new Label();
            this.lblCardholderName = new Label();
            this.txtCardholderName = new TextBox();
            this.lblCardNumber = new Label();
            this.txtCardNumber = new TextBox();
            this.lblExpiryDate = new Label();
            this.txtExpiryDate = new TextBox();
            this.lblCvv = new Label();
            this.txtCvv = new TextBox();
            this.panelErrorBanner = new Panel();
            this.lblValidationError = new Label();
            this.btnSubmitPayment = new Button();
            this.btnResetForm = new Button();

            this.panelSummaryCard = new Panel();
            this.lblSummaryHeading = new Label();
            this.lblOrderItemsSummary = new Label();
            this.lblSubtotalLine = new Label();
            this.lblDiscountLine = new Label();
            this.lblFeeLine = new Label();
            this.lblFinalTotalLine = new Label();

            this.panelInventoryCard = new Panel();
            this.lblInventoryHeading = new Label();
            this.lblZoneInventoryLine = new Label();
            this.lblStadiumInventoryLine = new Label();
            this.lblReceiptLine = new Label();

            this.panelTopHeader.SuspendLayout();
            this.panelPaymentCard.SuspendLayout();
            this.panelErrorBanner.SuspendLayout();
            this.panelSummaryCard.SuspendLayout();
            this.panelInventoryCard.SuspendLayout();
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
            this.lblHeaderTitle.Text = "Secure Card Checkout — KIWIARENA";

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblHeaderSubtitle.Location = new Point(144, 43);
            this.lblHeaderSubtitle.Text = "Enter card details, review final NZD payment summary, and update live stadium seat inventory";

            // panelPaymentCard
            this.panelPaymentCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelPaymentCard.Controls.Add(this.btnResetForm);
            this.panelPaymentCard.Controls.Add(this.btnSubmitPayment);
            this.panelPaymentCard.Controls.Add(this.panelErrorBanner);
            this.panelPaymentCard.Controls.Add(this.txtCvv);
            this.panelPaymentCard.Controls.Add(this.lblCvv);
            this.panelPaymentCard.Controls.Add(this.txtExpiryDate);
            this.panelPaymentCard.Controls.Add(this.lblExpiryDate);
            this.panelPaymentCard.Controls.Add(this.txtCardNumber);
            this.panelPaymentCard.Controls.Add(this.lblCardNumber);
            this.panelPaymentCard.Controls.Add(this.txtCardholderName);
            this.panelPaymentCard.Controls.Add(this.lblCardholderName);
            this.panelPaymentCard.Controls.Add(this.lblCardBrandBadge);
            this.panelPaymentCard.Controls.Add(this.lblPaymentHeading);
            this.panelPaymentCard.Location = new Point(22, 96);
            this.panelPaymentCard.Size = new Size(730, 625);

            // lblPaymentHeading
            this.lblPaymentHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblPaymentHeading.ForeColor = Color.White;
            this.lblPaymentHeading.Location = new Point(24, 20);
            this.lblPaymentHeading.Size = new Size(420, 30);
            this.lblPaymentHeading.Text = "Credit / Debit Card Details";

            // lblCardBrandBadge
            this.lblCardBrandBadge.BackColor = Color.FromArgb(30, 46, 90);
            this.lblCardBrandBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCardBrandBadge.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblCardBrandBadge.Location = new Point(540, 22);
            this.lblCardBrandBadge.Size = new Size(164, 28);
            this.lblCardBrandBadge.Text = "VISA / MASTERCARD";
            this.lblCardBrandBadge.TextAlign = ContentAlignment.MiddleCenter;

            // lblCardholderName
            this.lblCardholderName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCardholderName.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblCardholderName.Location = new Point(24, 68);
            this.lblCardholderName.Size = new Size(680, 22);
            this.lblCardholderName.Text = "Cardholder Name";

            // txtCardholderName
            this.txtCardholderName.BackColor = Color.FromArgb(30, 46, 90);
            this.txtCardholderName.BorderStyle = BorderStyle.FixedSingle;
            this.txtCardholderName.Font = new Font("Segoe UI", 11F);
            this.txtCardholderName.ForeColor = Color.White;
            this.txtCardholderName.Location = new Point(24, 94);
            this.txtCardholderName.MaxLength = 80;
            this.txtCardholderName.Size = new Size(680, 34);

            // lblCardNumber
            this.lblCardNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCardNumber.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblCardNumber.Location = new Point(24, 144);
            this.lblCardNumber.Size = new Size(680, 22);
            this.lblCardNumber.Text = "Card Number (13–19 digits)";

            // txtCardNumber
            this.txtCardNumber.BackColor = Color.FromArgb(30, 46, 90);
            this.txtCardNumber.BorderStyle = BorderStyle.FixedSingle;
            this.txtCardNumber.Font = new Font("Segoe UI", 11F);
            this.txtCardNumber.ForeColor = Color.White;
            this.txtCardNumber.Location = new Point(24, 170);
            this.txtCardNumber.MaxLength = 23;
            this.txtCardNumber.Size = new Size(680, 34);

            // lblExpiryDate
            this.lblExpiryDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblExpiryDate.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblExpiryDate.Location = new Point(24, 220);
            this.lblExpiryDate.Size = new Size(320, 22);
            this.lblExpiryDate.Text = "Expiry Date (MM/YY)";

            // txtExpiryDate
            this.txtExpiryDate.BackColor = Color.FromArgb(30, 46, 90);
            this.txtExpiryDate.BorderStyle = BorderStyle.FixedSingle;
            this.txtExpiryDate.Font = new Font("Segoe UI", 11F);
            this.txtExpiryDate.ForeColor = Color.White;
            this.txtExpiryDate.Location = new Point(24, 246);
            this.txtExpiryDate.MaxLength = 5;
            this.txtExpiryDate.Size = new Size(320, 34);

            // lblCvv
            this.lblCvv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCvv.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblCvv.Location = new Point(384, 220);
            this.lblCvv.Size = new Size(320, 22);
            this.lblCvv.Text = "CVV / Security Code (3–4 digits)";

            // txtCvv
            this.txtCvv.BackColor = Color.FromArgb(30, 46, 90);
            this.txtCvv.BorderStyle = BorderStyle.FixedSingle;
            this.txtCvv.Font = new Font("Segoe UI", 11F);
            this.txtCvv.ForeColor = Color.White;
            this.txtCvv.Location = new Point(384, 246);
            this.txtCvv.MaxLength = 4;
            this.txtCvv.Size = new Size(320, 34);
            this.txtCvv.UseSystemPasswordChar = true;

            // panelErrorBanner
            this.panelErrorBanner.BackColor = Color.FromArgb(69, 26, 26);
            this.panelErrorBanner.Controls.Add(this.lblValidationError);
            this.panelErrorBanner.Location = new Point(24, 304);
            this.panelErrorBanner.Size = new Size(680, 118);
            this.panelErrorBanner.Visible = false;

            // lblValidationError
            this.lblValidationError.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblValidationError.ForeColor = Color.FromArgb(254, 202, 202);
            this.lblValidationError.Location = new Point(14, 12);
            this.lblValidationError.Size = new Size(652, 94);
            this.lblValidationError.Text = "";

            // btnSubmitPayment
            this.btnSubmitPayment.BackColor = Color.FromArgb(240, 84, 35);
            this.btnSubmitPayment.FlatAppearance.BorderSize = 0;
            this.btnSubmitPayment.FlatStyle = FlatStyle.Flat;
            this.btnSubmitPayment.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSubmitPayment.ForeColor = Color.White;
            this.btnSubmitPayment.Location = new Point(24, 448);
            this.btnSubmitPayment.Size = new Size(465, 48);
            this.btnSubmitPayment.Text = "Submit Payment";
            this.btnSubmitPayment.UseVisualStyleBackColor = false;

            // btnResetForm
            this.btnResetForm.BackColor = Color.FromArgb(30, 46, 90);
            this.btnResetForm.FlatAppearance.BorderSize = 0;
            this.btnResetForm.FlatStyle = FlatStyle.Flat;
            this.btnResetForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnResetForm.ForeColor = Color.White;
            this.btnResetForm.Location = new Point(504, 448);
            this.btnResetForm.Size = new Size(200, 48);
            this.btnResetForm.Text = "Clear Fields";
            this.btnResetForm.UseVisualStyleBackColor = false;

            // panelSummaryCard
            this.panelSummaryCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelSummaryCard.Controls.Add(this.lblFinalTotalLine);
            this.panelSummaryCard.Controls.Add(this.lblFeeLine);
            this.panelSummaryCard.Controls.Add(this.lblDiscountLine);
            this.panelSummaryCard.Controls.Add(this.lblSubtotalLine);
            this.panelSummaryCard.Controls.Add(this.lblOrderItemsSummary);
            this.panelSummaryCard.Controls.Add(this.lblSummaryHeading);
            this.panelSummaryCard.Location = new Point(772, 96);
            this.panelSummaryCard.Size = new Size(482, 342);

            // lblSummaryHeading
            this.lblSummaryHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblSummaryHeading.ForeColor = Color.White;
            this.lblSummaryHeading.Location = new Point(22, 18);
            this.lblSummaryHeading.Size = new Size(438, 30);
            this.lblSummaryHeading.Text = "Final Payment Summary";

            // lblOrderItemsSummary
            this.lblOrderItemsSummary.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            this.lblOrderItemsSummary.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblOrderItemsSummary.Location = new Point(22, 56);
            this.lblOrderItemsSummary.Size = new Size(438, 72);
            this.lblOrderItemsSummary.Text = "";

            // lblSubtotalLine
            this.lblSubtotalLine.Font = new Font("Segoe UI", 10F);
            this.lblSubtotalLine.ForeColor = Color.White;
            this.lblSubtotalLine.Location = new Point(22, 140);
            this.lblSubtotalLine.Size = new Size(438, 25);
            this.lblSubtotalLine.Text = "Subtotal: $0.00 NZD";

            // lblDiscountLine
            this.lblDiscountLine.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDiscountLine.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblDiscountLine.Location = new Point(22, 170);
            this.lblDiscountLine.Size = new Size(438, 25);
            this.lblDiscountLine.Text = "Discount: -$0.00 NZD";

            // lblFeeLine
            this.lblFeeLine.Font = new Font("Segoe UI", 10F);
            this.lblFeeLine.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblFeeLine.Location = new Point(22, 200);
            this.lblFeeLine.Size = new Size(438, 25);
            this.lblFeeLine.Text = "Booking Fee: +$0.00 NZD";

            // lblFinalTotalLine
            this.lblFinalTotalLine.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblFinalTotalLine.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblFinalTotalLine.Location = new Point(22, 256);
            this.lblFinalTotalLine.Size = new Size(438, 38);
            this.lblFinalTotalLine.Text = "Final Total: $0.00 NZD";

            // panelInventoryCard
            this.panelInventoryCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelInventoryCard.Controls.Add(this.lblReceiptLine);
            this.panelInventoryCard.Controls.Add(this.lblStadiumInventoryLine);
            this.panelInventoryCard.Controls.Add(this.lblZoneInventoryLine);
            this.panelInventoryCard.Controls.Add(this.lblInventoryHeading);
            this.panelInventoryCard.Location = new Point(772, 456);
            this.panelInventoryCard.Size = new Size(482, 265);

            // lblInventoryHeading
            this.lblInventoryHeading.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblInventoryHeading.ForeColor = Color.White;
            this.lblInventoryHeading.Location = new Point(22, 18);
            this.lblInventoryHeading.Size = new Size(438, 28);
            this.lblInventoryHeading.Text = "Stadium Ticket Inventory";

            // lblZoneInventoryLine
            this.lblZoneInventoryLine.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblZoneInventoryLine.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblZoneInventoryLine.Location = new Point(22, 58);
            this.lblZoneInventoryLine.Size = new Size(438, 46);
            this.lblZoneInventoryLine.Text = "";

            // lblStadiumInventoryLine
            this.lblStadiumInventoryLine.Font = new Font("Segoe UI", 10F);
            this.lblStadiumInventoryLine.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblStadiumInventoryLine.Location = new Point(22, 112);
            this.lblStadiumInventoryLine.Size = new Size(438, 42);
            this.lblStadiumInventoryLine.Text = "";

            // lblReceiptLine
            this.lblReceiptLine.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblReceiptLine.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblReceiptLine.Location = new Point(22, 164);
            this.lblReceiptLine.Size = new Size(438, 82);
            this.lblReceiptLine.Text = "Status: Awaiting payment submission.";

            // Form6
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.ClientSize = new Size(1276, 745);
            this.Controls.Add(this.panelInventoryCard);
            this.Controls.Add(this.panelSummaryCard);
            this.Controls.Add(this.panelPaymentCard);
            this.Controls.Add(this.panelTopHeader);
            this.MinimumSize = new Size(1120, 680);
            this.Name = "Form6";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KIWIARENA — Credit Card Payment";

            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.panelPaymentCard.ResumeLayout(false);
            this.panelPaymentCard.PerformLayout();
            this.panelErrorBanner.ResumeLayout(false);
            this.panelSummaryCard.ResumeLayout(false);
            this.panelInventoryCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}