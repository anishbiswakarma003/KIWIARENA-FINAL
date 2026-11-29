using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    public partial class Form5 : Form
    {
        private readonly Color colorNavyCard = Color.FromArgb(23, 35, 69);
        private readonly Color colorNavyElevated = Color.FromArgb(30, 46, 90);
        private readonly Color colorOrange = Color.FromArgb(240, 84, 35);
        private readonly Color colorGold = Color.FromArgb(245, 158, 11);
        private readonly Color colorTextMuted = Color.FromArgb(148, 163, 184);
        private readonly Color colorBorder = Color.FromArgb(51, 65, 85);

        private readonly List<CartEntry> entries = new List<CartEntry>();
        private int sampleCounter = 0;

        public decimal CurrentTotalPayable { get; private set; }
        public bool CheckoutRequested { get; private set; }

        public Form5()
        {
            InitializeComponent();
            panelSummaryCard.Paint += DrawPanelBorder;

            btnBack.Click += (s, e) => this.Close();
            chkPromoDiscount.CheckedChanged += (s, e) => RecalculateAndRender();
            btnAddDemoItem.Click += (s, e) => AddSampleTicket();

            btnClearCart.Click += (s, e) =>
            {
                if (entries.Count == 0)
                {
                    return;
                }

                entries.Clear();
                lblCartFeedback.ForeColor = colorGold;
                lblCartFeedback.Text = "All items cleared from cart.";
                RecalculateAndRender();
            };

            btnProceedCheckout.Click += (s, e) =>
            {
                if (entries.Count == 0)
                {
                    MessageBox.Show("Your cart is empty. Add tickets before proceeding to payment.",
                        "Shopping Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CheckoutRequested = true;
                lblCartFeedback.ForeColor = Color.FromArgb(74, 222, 128);
                lblCartFeedback.Text = $"Ready for payment: ${CurrentTotalPayable:0.00} NZD across {GetTotalTicketCount()} ticket(s).";

                MessageBox.Show(
                    $"Order reviewed! Total Payable: ${CurrentTotalPayable:0.00} NZD ({GetTotalTicketCount()} ticket(s)).",
                    "KIWIARENA Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            SeedStarterItems();
            RecalculateAndRender();
        }

        public void AddCartItem(
            string matchTitle,
            string teams,
            string venue,
            string date,
            string seatingZone,
            decimal unitPrice,
            int quantity)
        {
            if (string.IsNullOrWhiteSpace(matchTitle) || unitPrice <= 0 || quantity <= 0)
            {
                return;
            }

            string zone = string.IsNullOrWhiteSpace(seatingZone) ? "General Stand" : seatingZone.Trim();

            for (int i = 0; i < entries.Count; i++)
            {
                CartEntry existing = entries[i];
                if (string.Equals(existing.MatchTitle, matchTitle.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(existing.SeatingZone, zone, StringComparison.OrdinalIgnoreCase))
                {
                    existing.Quantity += quantity;
                    lblCartFeedback.ForeColor = Color.FromArgb(74, 222, 128);
                    lblCartFeedback.Text = $"Updated quantity for {existing.MatchTitle} ({existing.SeatingZone}).";
                    RecalculateAndRender();
                    return;
                }
            }

            entries.Add(new CartEntry
            {
                MatchTitle = matchTitle.Trim(),
                Teams = string.IsNullOrWhiteSpace(teams) ? "NZ Fixture" : teams.Trim(),
                Venue = string.IsNullOrWhiteSpace(venue) ? "Eden Park, Auckland" : venue.Trim(),
                Date = string.IsNullOrWhiteSpace(date) ? "2026-12-05" : date.Trim(),
                SeatingZone = zone,
                UnitPrice = Math.Round(unitPrice, 2),
                Quantity = quantity
            });

            lblCartFeedback.ForeColor = Color.FromArgb(74, 222, 128);
            lblCartFeedback.Text = $"Added {quantity} x {zone} for {matchTitle.Trim()}.";
            RecalculateAndRender();
        }

        private void SeedStarterItems()
        {
            AddCartItem("Super Rugby Pacific Opener", "Blues vs Crusaders", "Eden Park, Auckland", "2026-03-06", "General Stand", 49.00m, 2);
            AddCartItem("1st T20I International", "Black Caps vs India", "Eden Park, Auckland", "2026-11-28", "VIP Box", 129.80m, 1);
            lblCartFeedback.Text = "";
        }

        private void AddSampleTicket()
        {
            sampleCounter++;
            if (sampleCounter % 2 == 1)
            {
                AddCartItem("A-League NZ Derby", "Auckland FC vs Wellington Phoenix", "Go Media Stadium, Auckland", "2026-12-05", "General Stand", 42.00m, 1);
            }
            else
            {
                AddCartItem("ASB Classic Men's Final", "ATP Championship", "Manuka Doctor Arena, Auckland", "2027-01-16", "VIP Box", 209.00m, 1);
            }
        }

        private int GetTotalTicketCount()
        {
            int count = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                count += entries[i].Quantity;
            }
            return count;
        }

        private void RecalculateAndRender()
        {
            flowCartItems.SuspendLayout();
            flowCartItems.Controls.Clear();

            decimal subtotal = 0m;
            int totalTickets = 0;

            if (entries.Count == 0)
            {
                Panel emptyCard = new Panel
                {
                    Size = new Size(790, 130),
                    BackColor = colorNavyCard
                };
                emptyCard.Paint += DrawPanelBorder;

                Label lblEmpty = new Label
                {
                    Location = new Point(20, 48),
                    Size = new Size(740, 32),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = colorTextMuted,
                    Text = "Your cart is empty. Click '+ Add Sample Ticket' or add a seating selection."
                };
                emptyCard.Controls.Add(lblEmpty);
                flowCartItems.Controls.Add(emptyCard);
            }
            else
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    CartEntry item = entries[i];
                    decimal lineSubtotal = Math.Round(item.UnitPrice * item.Quantity, 2);
                    subtotal += lineSubtotal;
                    totalTickets += item.Quantity;

                    flowCartItems.Controls.Add(CreateCartItemCard(item, lineSubtotal));
                }
            }

            decimal discount = chkPromoDiscount.Checked ? Math.Round(subtotal * 0.25m, 2) : 0m;
            decimal afterDiscount = subtotal - discount;
            decimal bookingFee = afterDiscount > 0m ? Math.Round(afterDiscount * 0.03m, 2) : 0m;
            decimal totalPayable = Math.Round(afterDiscount + bookingFee, 2);

            CurrentTotalPayable = totalPayable;

            lblItemCountValue.Text = $"Total Tickets: {totalTickets} across {entries.Count} item(s)";
            lblSubtotalValue.Text = $"Subtotal: ${subtotal:0.00} NZD";
            lblDiscountValue.Text = $"Discount (25%): -${discount:0.00} NZD";
            lblBookingFeeValue.Text = $"Booking Fee (3%): +${bookingFee:0.00} NZD";
            lblTotalPayableValue.Text = $"Total Payable: ${totalPayable:0.00} NZD";

            flowCartItems.ResumeLayout(true);
        }

        private Panel CreateCartItemCard(CartEntry item, decimal lineSubtotal)
        {
            Panel card = new Panel
            {
                Size = new Size(790, 114),
                Margin = new Padding(0, 0, 0, 12),
                BackColor = colorNavyCard
            };
            card.Paint += DrawPanelBorder;

            Label lblTitle = new Label
            {
                Location = new Point(16, 12),
                Size = new Size(465, 26),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = $"{item.MatchTitle}  ({item.Teams})"
            };

            Label lblZoneBadge = new Label
            {
                Location = new Point(488, 14),
                Size = new Size(150, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = item.SeatingZone.IndexOf("VIP", StringComparison.OrdinalIgnoreCase) >= 0 ? colorGold : Color.White,
                BackColor = colorNavyElevated,
                Text = item.SeatingZone.ToUpperInvariant()
            };

            Label lblMeta = new Label
            {
                Location = new Point(16, 42),
                Size = new Size(465, 24),
                Font = new Font("Segoe UI", 9F),
                ForeColor = colorTextMuted,
                Text = $"{item.Venue}  •  {item.Date}  •  ${item.UnitPrice:0.00} NZD each"
            };

            Label lblItemSub = new Label
            {
                Location = new Point(16, 70),
                Size = new Size(465, 26),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 222, 128),
                Text = $"Item Subtotal: ${lineSubtotal:0.00} NZD"
            };

            Button btnDec = new Button
            {
                Location = new Point(492, 54),
                Size = new Size(34, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "-"
            };
            btnDec.FlatAppearance.BorderSize = 0;
            btnDec.Click += (s, e) =>
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                    lblCartFeedback.ForeColor = Color.White;
                    lblCartFeedback.Text = $"Decreased quantity for {item.MatchTitle} ({item.SeatingZone}) to {item.Quantity}.";
                }
                else
                {
                    entries.Remove(item);
                    lblCartFeedback.ForeColor = colorGold;
                    lblCartFeedback.Text = $"Removed {item.MatchTitle} ({item.SeatingZone}) from cart.";
                }
                RecalculateAndRender();
            };

            Label lblQty = new Label
            {
                Location = new Point(530, 54),
                Size = new Size(44, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = item.Quantity.ToString()
            };

            Button btnInc = new Button
            {
                Location = new Point(578, 54),
                Size = new Size(34, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "+"
            };
            btnInc.FlatAppearance.BorderSize = 0;
            btnInc.Click += (s, e) =>
            {
                if (item.Quantity < 20)
                {
                    item.Quantity++;
                    lblCartFeedback.ForeColor = Color.White;
                    lblCartFeedback.Text = $"Increased quantity for {item.MatchTitle} ({item.SeatingZone}) to {item.Quantity}.";
                    RecalculateAndRender();
                }
            };

            Button btnRemove = new Button
            {
                Location = new Point(662, 38),
                Size = new Size(110, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(153, 27, 27),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Remove"
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += (s, e) =>
            {
                entries.Remove(item);
                lblCartFeedback.ForeColor = colorGold;
                lblCartFeedback.Text = $"Removed {item.MatchTitle} ({item.SeatingZone}) from cart.";
                RecalculateAndRender();
            };

            card.Controls.AddRange(new Control[]
            {
                lblTitle, lblZoneBadge, lblMeta, lblItemSub,
                btnDec, lblQty, btnInc, btnRemove
            });

            return card;
        }

        private void DrawPanelBorder(object sender, PaintEventArgs e)
        {
            if (sender is Control ctrl)
            {
                using (Pen pen = new Pen(colorBorder, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
                }
            }
        }

        private sealed class CartEntry
        {
            public string MatchTitle { get; set; }
            public string Teams { get; set; }
            public string Venue { get; set; }
            public string Date { get; set; }
            public string SeatingZone { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        }
    }
}