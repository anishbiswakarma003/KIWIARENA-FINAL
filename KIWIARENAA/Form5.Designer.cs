using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTopHeader;
        private Button btnBack;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Button btnAddDemoItem;

        private Panel panelItemsContainer;
        private FlowLayoutPanel flowCartItems;

        private Panel panelSummaryCard;
        private Label lblSummaryHeading;
        private Label lblItemCountValue;
        private Label lblSubtotalValue;
        private CheckBox chkPromoDiscount;
        private Label lblDiscountValue;
        private Label lblBookingFeeValue;
        private Label lblTotalPayableValue;
        private Button btnProceedCheckout;
        private Button btnClearCart;
        private Label lblCartFeedback;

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
            this.btnAddDemoItem = new Button();

            this.panelItemsContainer = new Panel();
            this.flowCartItems = new FlowLayoutPanel();

            this.panelSummaryCard = new Panel();
            this.lblSummaryHeading = new Label();
            this.lblItemCountValue = new Label();
            this.lblSubtotalValue = new Label();
            this.chkPromoDiscount = new CheckBox();
            this.lblDiscountValue = new Label();
            this.lblBookingFeeValue = new Label();
            this.lblTotalPayableValue = new Label();
            this.btnProceedCheckout = new Button();
            this.btnClearCart = new Button();
            this.lblCartFeedback = new Label();

            this.panelTopHeader.SuspendLayout();
            this.panelItemsContainer.SuspendLayout();
            this.panelSummaryCard.SuspendLayout();
            this.SuspendLayout();

            // panelTopHeader
            this.panelTopHeader.BackColor = Color.FromArgb(11, 19, 43);
            this.panelTopHeader.Controls.Add(this.btnAddDemoItem);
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
            this.lblHeaderTitle.Text = "Shopping Cart — KIWIARENA";

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblHeaderSubtitle.Location = new Point(144, 43);
            this.lblHeaderSubtitle.Text = "Review selected match tickets & seating zones, update quantities, or remove items";

            // btnAddDemoItem
            this.btnAddDemoItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnAddDemoItem.BackColor = Color.FromArgb(30, 46, 90);
            this.btnAddDemoItem.FlatAppearance.BorderSize = 0;
            this.btnAddDemoItem.FlatStyle = FlatStyle.Flat;
            this.btnAddDemoItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAddDemoItem.ForeColor = Color.FromArgb(245, 158, 11);
            this.btnAddDemoItem.Location = new Point(1068, 20);
            this.btnAddDemoItem.Size = new Size(185, 36);
            this.btnAddDemoItem.Text = "+ Add Sample Ticket";
            this.btnAddDemoItem.UseVisualStyleBackColor = false;

            // panelItemsContainer
            this.panelItemsContainer.AutoScroll = true;
            this.panelItemsContainer.BackColor = Color.FromArgb(15, 23, 42);
            this.panelItemsContainer.Location = new Point(22, 96);
            this.panelItemsContainer.Size = new Size(825, 625);

            // flowCartItems
            this.flowCartItems.AutoSize = true;
            this.flowCartItems.BackColor = Color.Transparent;
            this.flowCartItems.FlowDirection = FlowDirection.TopDown;
            this.flowCartItems.Location = new Point(0, 0);
            this.flowCartItems.Size = new Size(800, 600);
            this.flowCartItems.WrapContents = false;

            // panelSummaryCard
            this.panelSummaryCard.BackColor = Color.FromArgb(23, 35, 69);
            this.panelSummaryCard.Controls.Add(this.lblCartFeedback);
            this.panelSummaryCard.Controls.Add(this.btnClearCart);
            this.panelSummaryCard.Controls.Add(this.btnProceedCheckout);
            this.panelSummaryCard.Controls.Add(this.lblTotalPayableValue);
            this.panelSummaryCard.Controls.Add(this.lblBookingFeeValue);
            this.panelSummaryCard.Controls.Add(this.lblDiscountValue);
            this.panelSummaryCard.Controls.Add(this.chkPromoDiscount);
            this.panelSummaryCard.Controls.Add(this.lblSubtotalValue);
            this.panelSummaryCard.Controls.Add(this.lblItemCountValue);
            this.panelSummaryCard.Controls.Add(this.lblSummaryHeading);
            this.panelSummaryCard.Location = new Point(865, 96);
            this.panelSummaryCard.Size = new Size(388, 625);

            // lblSummaryHeading
            this.lblSummaryHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblSummaryHeading.ForeColor = Color.White;
            this.lblSummaryHeading.Location = new Point(20, 18);
            this.lblSummaryHeading.Size = new Size(345, 30);
            this.lblSummaryHeading.Text = "Order Summary";

            // lblItemCountValue
            this.lblItemCountValue.Font = new Font("Segoe UI", 10F);
            this.lblItemCountValue.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblItemCountValue.Location = new Point(20, 64);
            this.lblItemCountValue.Size = new Size(345, 26);
            this.lblItemCountValue.Text = "Total Tickets: 0";

            // lblSubtotalValue
            this.lblSubtotalValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblSubtotalValue.ForeColor = Color.White;
            this.lblSubtotalValue.Location = new Point(20, 98);
            this.lblSubtotalValue.Size = new Size(345, 26);
            this.lblSubtotalValue.Text = "Subtotal: $0.00 NZD";

            // chkPromoDiscount
            this.chkPromoDiscount.Checked = true;
            this.chkPromoDiscount.CheckState = CheckState.Checked;
            this.chkPromoDiscount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.chkPromoDiscount.ForeColor = Color.FromArgb(245, 158, 11);
            this.chkPromoDiscount.Location = new Point(20, 136);
            this.chkPromoDiscount.Size = new Size(345, 28);
            this.chkPromoDiscount.Text = "Apply Black Friday / Member Discount (25%)";

            // lblDiscountValue
            this.lblDiscountValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDiscountValue.ForeColor = Color.FromArgb(74, 222, 128);
            this.lblDiscountValue.Location = new Point(20, 170);
            this.lblDiscountValue.Size = new Size(345, 26);
            this.lblDiscountValue.Text = "Discount: -$0.00 NZD";

            // lblBookingFeeValue
            this.lblBookingFeeValue.Font = new Font("Segoe UI", 10F);
            this.lblBookingFeeValue.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblBookingFeeValue.Location = new Point(20, 202);
            this.lblBookingFeeValue.Size = new Size(345, 26);
            this.lblBookingFeeValue.Text = "Service / Booking Fee: $0.00 NZD";

            // lblTotalPayableValue
            this.lblTotalPayableValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTotalPayableValue.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblTotalPayableValue.Location = new Point(20, 248);
            this.lblTotalPayableValue.Size = new Size(345, 36);
            this.lblTotalPayableValue.Text = "Total Payable: $0.00 NZD";

            // btnProceedCheckout
            this.btnProceedCheckout.BackColor = Color.FromArgb(240, 84, 35);
            this.btnProceedCheckout.FlatAppearance.BorderSize = 0;
            this.btnProceedCheckout.FlatStyle = FlatStyle.Flat;
            this.btnProceedCheckout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.btnProceedCheckout.ForeColor = Color.White;
            this.btnProceedCheckout.Location = new Point(20, 304);
            this.btnProceedCheckout.Size = new Size(348, 44);
            this.btnProceedCheckout.Text = "Proceed to Payment";
            this.btnProceedCheckout.UseVisualStyleBackColor = false;

            // btnClearCart
            this.btnClearCart.BackColor = Color.FromArgb(30, 46, 90);
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = FlatStyle.Flat;
            this.btnClearCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnClearCart.ForeColor = Color.White;
            this.btnClearCart.Location = new Point(20, 358);
            this.btnClearCart.Size = new Size(348, 38);
            this.btnClearCart.Text = "Clear All Items";
            this.btnClearCart.UseVisualStyleBackColor = false;

            // lblCartFeedback
            this.lblCartFeedback.Font = new Font("Segoe UI", 9.2F);
            this.lblCartFeedback.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblCartFeedback.Location = new Point(20, 412);
            this.lblCartFeedback.Size = new Size(348, 185);
            this.lblCartFeedback.Text = "";

            // Form5
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.ClientSize = new Size(1276, 745);
            this.Controls.Add(this.panelSummaryCard);
            this.Controls.Add(this.panelItemsContainer);
            this.Controls.Add(this.panelTopHeader);
            this.MinimumSize = new Size(1120, 680);
            this.Name = "Form5";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KIWIARENA — Shopping Cart";

            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.panelItemsContainer.ResumeLayout(false);
            this.panelItemsContainer.PerformLayout();
            this.panelSummaryCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}