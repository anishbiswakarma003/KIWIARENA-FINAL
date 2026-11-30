using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;

namespace KIWIARENAA
{
    public partial class Form6 : Form
    {
        private readonly Color colorNavyElevated = Color.FromArgb(30, 46, 90);
        private readonly Color colorBorder = Color.FromArgb(51, 65, 85);
        private readonly Color colorSuccess = Color.FromArgb(74, 222, 128);
        private readonly Color colorWarning = Color.FromArgb(245, 158, 11);

        private string matchTitle = "Super Rugby Pacific Opener";
        private string venueName = "Eden Park, Auckland";
        private string seatingZone = "General Stand";
        private int ticketQuantity = 2;
        private decimal unitTicketPrice = 49.00m;
        private decimal discountAmount = 24.50m;
        private decimal bookingFeeAmount = 2.21m;

        private int zoneAvailableSeats = 420;
        private int zoneTotalSeats = 500;
        private int stadiumAvailableSeats = 18400;
        private int stadiumTotalSeats = 22000;

        private bool formattingCardNumber = false;

        public bool PaymentCompleted { get; private set; }
        public string TransactionReference { get; private set; }
        public int UpdatedZoneAvailableSeats => zoneAvailableSeats;
        public int UpdatedStadiumAvailableSeats => stadiumAvailableSeats;

        public Form6()
        {
            InitializeComponent();
            BindEvents();
            RefreshSummaryAndInventory();
        }

        public Form6(
            string title,
            string venue,
            string zone,
            int quantity,
            decimal unitPrice,
            decimal discount,
            decimal bookingFee,
            int zoneRemaining,
            int zoneCapacity,
            int stadiumRemaining,
            int stadiumCapacity) : this()
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                matchTitle = title.Trim();
            }

            if (!string.IsNullOrWhiteSpace(venue))
            {
                venueName = venue.Trim();
            }

            if (!string.IsNullOrWhiteSpace(zone))
            {
                seatingZone = zone.Trim();
            }

            if (quantity > 0)
            {
                ticketQuantity = quantity;
            }

            if (unitPrice > 0m)
            {
                unitTicketPrice = Math.Round(unitPrice, 2);
            }

            discountAmount = Math.Max(0m, Math.Round(discount, 2));
            bookingFeeAmount = Math.Max(0m, Math.Round(bookingFee, 2));

            if (zoneCapacity > 0)
            {
                zoneTotalSeats = zoneCapacity;
                zoneAvailableSeats = Math.Max(0, Math.Min(zoneRemaining, zoneCapacity));
            }

            if (stadiumCapacity > 0)
            {
                stadiumTotalSeats = stadiumCapacity;
                stadiumAvailableSeats = Math.Max(0, Math.Min(stadiumRemaining, stadiumCapacity));
            }

            RefreshSummaryAndInventory();
        }

        private void BindEvents()
        {
            panelPaymentCard.Paint += DrawPanelBorder;
            panelSummaryCard.Paint += DrawPanelBorder;
            panelInventoryCard.Paint += DrawPanelBorder;

            btnBack.Click += (s, e) => this.Close();
            btnResetForm.Click += (s, e) => ClearPaymentInputs();

            txtCardNumber.TextChanged += (s, e) => FormatCardNumberInput();
            btnSubmitPayment.Click += (s, e) => SubmitPaymentTransaction();
        }

        private void FormatCardNumberInput()
        {
            if (formattingCardNumber)
            {
                return;
            }

            formattingCardNumber = true;
            string digitsOnly = ExtractDigits(txtCardNumber.Text);
            if (digitsOnly.Length > 19)
            {
                digitsOnly = digitsOnly.Substring(0, 19);
            }

            StringBuilder grouped = new StringBuilder();
            for (int i = 0; i < digitsOnly.Length; i++)
            {
                if (i > 0 && i % 4 == 0)
                {
                    grouped.Append(' ');
                }
                grouped.Append(digitsOnly[i]);
            }

            string formatted = grouped.ToString();
            if (txtCardNumber.Text != formatted)
            {
                txtCardNumber.Text = formatted;
                txtCardNumber.SelectionStart = formatted.Length;
            }

            UpdateCardBrandBadge(digitsOnly);
            formattingCardNumber = false;
        }

        private void UpdateCardBrandBadge(string digitsOnly)
        {
            if (string.IsNullOrEmpty(digitsOnly))
            {
                lblCardBrandBadge.Text = "VISA / MASTERCARD";
                lblCardBrandBadge.ForeColor = colorWarning;
                return;
            }

            if (digitsOnly[0] == '4')
            {
                lblCardBrandBadge.Text = "VISA";
                lblCardBrandBadge.ForeColor = colorSuccess;
            }
            else if (digitsOnly.Length >= 2)
            {
                int prefix2;
                if (int.TryParse(digitsOnly.Substring(0, 2), out prefix2) && prefix2 >= 51 && prefix2 <= 55)
                {
                    lblCardBrandBadge.Text = "MASTERCARD";
                    lblCardBrandBadge.ForeColor = colorSuccess;
                }
                else
                {
                    lblCardBrandBadge.Text = "CARD DETECTED";
                    lblCardBrandBadge.ForeColor = Color.White;
                }
            }
        }

        private void RefreshSummaryAndInventory()
        {
            decimal subtotal = Math.Round(unitTicketPrice * ticketQuantity, 2);
            decimal appliedDiscount = Math.Min(subtotal, discountAmount);
            decimal finalTotal = Math.Max(0m, Math.Round(subtotal - appliedDiscount + bookingFeeAmount, 2));

            lblOrderItemsSummary.Text =
                $"{matchTitle}\n" +
                $"Zone: {seatingZone}  •  Qty: {ticketQuantity} x ${unitTicketPrice:0.00} NZD\n" +
                $"Venue: {venueName}";

            lblSubtotalLine.Text = $"Subtotal: ${subtotal:0.00} NZD";
            lblDiscountLine.Text = $"Discount Applied: -${appliedDiscount:0.00} NZD";
            lblFeeLine.Text = $"Booking Fee: +${bookingFeeAmount:0.00} NZD";
            lblFinalTotalLine.Text = $"Final Total: ${finalTotal:0.00} NZD";

            lblZoneInventoryLine.Text =
                $"{seatingZone} Remaining: {zoneAvailableSeats} / {zoneTotalSeats} seats";

            lblStadiumInventoryLine.Text =
                $"Stadium Overall Remaining: {stadiumAvailableSeats} / {stadiumTotalSeats} seats";

            btnSubmitPayment.Text = $"Submit Payment (${finalTotal:0.00} NZD)";
        }

        private void SubmitPaymentTransaction()
        {
            PaymentCompleted = false;
            TransactionReference = string.Empty;

            List<string> errors = ValidatePaymentInputs();
            if (errors.Count > 0)
            {
                ShowValidationErrors(errors);
                return;
            }

            if (ticketQuantity <= 0 || ticketQuantity > zoneAvailableSeats || ticketQuantity > stadiumAvailableSeats)
            {
                List<string> seatErrors = new List<string>
        {
            $"Requested {ticketQuantity} ticket(s), but only {zoneAvailableSeats} seat(s) remain in {seatingZone} ({stadiumAvailableSeats} in stadium)."
        };
                ShowValidationErrors(seatErrors);
                return;
            }

            HideValidationErrors();

            string generatedRef = "TXN-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
            decimal subtotal = Math.Round(unitTicketPrice * ticketQuantity, 2);
            decimal appliedDiscount = Math.Min(subtotal, discountAmount);
            decimal finalTotal = Math.Max(0m, Math.Round(subtotal - appliedDiscount + bookingFeeAmount, 2));

            bool paymentSucceeded = ProcessCardCharge(generatedRef, finalTotal);
            if (!paymentSucceeded)
            {
                ShowValidationErrors(new List<string>
        {
            "• Card payment could not be completed. No tickets were issued."
        });
                return;
            }

            zoneAvailableSeats -= ticketQuantity;
            stadiumAvailableSeats -= ticketQuantity;
            TransactionReference = generatedRef;
            PaymentCompleted = true;

            AppendIssuedTicketToCsv(TransactionReference, finalTotal);
            RefreshSummaryAndInventory();

            lblReceiptLine.ForeColor = colorSuccess;
            lblReceiptLine.Text =
                $"PAYMENT APPROVED ({TransactionReference})\n" +
                $"Paid ${finalTotal:0.00} NZD • Inventory updated immediately.";

            btnSubmitPayment.Enabled = false;
            btnSubmitPayment.BackColor = colorNavyElevated;
            btnSubmitPayment.Text = "Payment Completed";

            MessageBox.Show(
                $"Payment successful!\n\n" +
                $"Reference: {TransactionReference}\n" +
                $"Amount Paid: ${finalTotal:0.00} NZD\n" +
                $"Updated {seatingZone} Availability: {zoneAvailableSeats} / {zoneTotalSeats}\n" +
                $"Updated Stadium Availability: {stadiumAvailableSeats} / {stadiumTotalSeats}",
                "KIWIARENA Payment Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (PaymentCompleted && !string.IsNullOrWhiteSpace(TransactionReference))
            {
                using (Form7 qrForm = new Form7())
                {
                    qrForm.ShowDialog(this);
                }
            }
        }

        private bool ProcessCardCharge(string referenceCode, decimal amountNzd)
        {
            return !string.IsNullOrWhiteSpace(referenceCode) && amountNzd >= 0m;
        }

        private void AppendIssuedTicketToCsv(string ticketCode, decimal totalPaid)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.Combine(baseDir, "Data");
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            string csvPath = Path.Combine(dataDir, "issued_tickets.csv");
            if (!File.Exists(csvPath))
            {
                File.WriteAllText(csvPath, "TicketCode,MatchTitle,Venue,SeatingZone,Quantity,TotalPaid,PurchasedAt" + Environment.NewLine);
            }

            string safeTitle = matchTitle.Replace(",", " ");
            string safeVenue = venueName.Replace(",", " ");
            string safeZone = seatingZone.Replace(",", " ");
            string stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

            string row = $"{ticketCode},{safeTitle},{safeVenue},{safeZone},{ticketQuantity},{totalPaid.ToString("0.00", CultureInfo.InvariantCulture)},{stamp}";
            File.AppendAllText(csvPath, row + Environment.NewLine);
        }


        private List<string> ValidatePaymentInputs()
        {
            List<string> errors = new List<string>();

            string holder = txtCardholderName.Text.Trim();
            if (holder.Length < 2)
            {
                errors.Add("• Enter a valid cardholder name (at least 2 characters).");
            }

            string cardDigits = ExtractDigits(txtCardNumber.Text);
            if (cardDigits.Length < 13 || cardDigits.Length > 19 || !PassesLuhnCheck(cardDigits))
            {
                errors.Add("• Enter a valid 13–19 digit credit or debit card number.");
            }

            string expiryText = txtExpiryDate.Text.Trim();
            int expMonth;
            int expYear2;
            if (!TryParseExpiry(expiryText, out expMonth, out expYear2))
            {
                errors.Add("• Enter a valid future expiry date in MM/YY format (e.g., 08/28).");
            }

            string cvvDigits = ExtractDigits(txtCvv.Text);
            if (cvvDigits.Length < 3 || cvvDigits.Length > 4)
            {
                errors.Add("• Enter a valid 3 or 4 digit CVV security code.");
            }

            return errors;
        }

        private bool TryParseExpiry(string expiry, out int month, out int yearTwoDigit)
        {
            month = 0;
            yearTwoDigit = 0;

            string[] parts = expiry.Split('/');
            if (parts.Length != 2 || parts[0].Length != 2 || parts[1].Length != 2)
            {
                return false;
            }

            if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out month) ||
                !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out yearTwoDigit))
            {
                return false;
            }

            if (month < 1 || month > 12)
            {
                return false;
            }

            int fullYear = 2000 + yearTwoDigit;
            DateTime expiryEndOfMonth = new DateTime(fullYear, month, 1).AddMonths(1).AddDays(-1);
            return expiryEndOfMonth >= DateTime.Today;
        }

        private bool PassesLuhnCheck(string digits)
        {
            int sum = 0;
            bool alternate = false;

            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int n = digits[i] - '0';
                if (n < 0 || n > 9)
                {
                    return false;
                }

                if (alternate)
                {
                    n *= 2;
                    if (n > 9)
                    {
                        n -= 9;
                    }
                }

                sum += n;
                alternate = !alternate;
            }

            return sum > 0 && (sum % 10 == 0);
        }

        private string ExtractDigits(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];
                if (ch >= '0' && ch <= '9')
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        private void ShowValidationErrors(List<string> errors)
        {
            panelErrorBanner.Visible = true;
            lblValidationError.Text = "Please fix the following payment issues:\n" + string.Join("\n", errors);

            MessageBox.Show(
                string.Join("\n", errors),
                "Payment Validation Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void HideValidationErrors()
        {
            panelErrorBanner.Visible = false;
            lblValidationError.Text = string.Empty;
        }

        private void ClearPaymentInputs()
        {
            txtCardholderName.Text = string.Empty;
            txtCardNumber.Text = string.Empty;
            txtExpiryDate.Text = string.Empty;
            txtCvv.Text = string.Empty;
            lblCardBrandBadge.Text = "VISA / MASTERCARD";
            lblCardBrandBadge.ForeColor = colorWarning;
            HideValidationErrors();
            btnSubmitPayment.Enabled = true;
            btnSubmitPayment.BackColor = Color.FromArgb(240, 84, 35);
            RefreshSummaryAndInventory();
        }

        private void DrawPanelBorder(object sender, PaintEventArgs e)
        {
            Control ctrl = sender as Control;
            if (ctrl != null)
            {
                using (Pen pen = new Pen(colorBorder, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
                }
            }
        }
    }
}