using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace KIWIARENAA
{
    public partial class Form7 : Form
    {
        private readonly Color colorNavyDark = Color.FromArgb(11, 19, 43);
        private readonly Color colorNavyCard = Color.FromArgb(23, 35, 69);
        private readonly Color colorNavyElevated = Color.FromArgb(30, 46, 90);
        private readonly Color colorOrange = Color.FromArgb(240, 84, 35);
        private readonly Color colorGold = Color.FromArgb(245, 158, 11);
        private readonly Color colorTextMuted = Color.FromArgb(148, 163, 184);
        private readonly Color colorBorder = Color.FromArgb(51, 65, 85);

        private readonly List<IssuedTicketItem> profileTickets = new List<IssuedTicketItem>();

        private string bookingReference = "TXN-8F4A21C9";
        private string matchTitle = "Super Rugby Pacific Opener";
        private string matchTeams = "Blues vs Crusaders";
        private string matchSport = "Rugby Union";
        private string venueName = "Eden Park, Auckland";
        private string matchDate = "2026-03-06";
        private string matchTime = "19:05";
        private string seatingZone = "General Stand";
        private int ticketQuantity = 2;
        private decimal amountPaid = 75.71m;
        private string holderName = "Kiwi Fan";
        private string holderEmail = "fan@kiwiarena.co.nz";

        private Bitmap currentQrBitmap;

        public string BookingReference => bookingReference;

        public Form7()
        {
            InitializeComponent();
            BindEvents();
            LoadProfileTicketsFromCsv();
            EnsureCurrentTicketInProfile(saveToDisk: true);
            RenderActiveTicket();
            RenderProfileTicketCards();
        }

        public Form7(
            string reference,
            string title,
            string teams,
            string sport,
            string venue,
            string date,
            string time,
            string zone,
            int quantity,
            decimal totalPaid,
            string accountHolderName,
            string accountHolderEmail) : this()
        {
            if (!string.IsNullOrWhiteSpace(reference))
            {
                bookingReference = reference.Trim();
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                matchTitle = title.Trim();
            }

            if (!string.IsNullOrWhiteSpace(teams))
            {
                matchTeams = teams.Trim();
            }

            if (!string.IsNullOrWhiteSpace(sport))
            {
                matchSport = sport.Trim();
            }

            if (!string.IsNullOrWhiteSpace(venue))
            {
                venueName = venue.Trim();
            }

            if (!string.IsNullOrWhiteSpace(date))
            {
                matchDate = date.Trim();
            }

            if (!string.IsNullOrWhiteSpace(time))
            {
                matchTime = time.Trim();
            }

            if (!string.IsNullOrWhiteSpace(zone))
            {
                seatingZone = zone.Trim();
            }

            if (quantity > 0)
            {
                ticketQuantity = quantity;
            }

            if (totalPaid >= 0m)
            {
                amountPaid = Math.Round(totalPaid, 2);
            }

            if (!string.IsNullOrWhiteSpace(accountHolderName))
            {
                holderName = accountHolderName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(accountHolderEmail))
            {
                holderEmail = accountHolderEmail.Trim();
            }

            EnsureCurrentTicketInProfile(saveToDisk: true);
            RenderActiveTicket();
            RenderProfileTicketCards();
        }

        private void BindEvents()
        {
            panelConfirmationCard.Paint += DrawPanelBorder;
            panelQrCard.Paint += DrawPanelBorder;
            panelProfileTicketsCard.Paint += DrawPanelBorder;

            btnBack.Click += (s, e) => this.Close();

            btnSaveToProfile.Click += (s, e) =>
            {
                EnsureCurrentTicketInProfile(saveToDisk: true);
                RenderProfileTicketCards();
                MessageBox.Show(
                    $"Digital ticket {bookingReference} is saved under {holderName}'s profile account.",
                    "Profile Account Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            btnDownloadQr.Click += (s, e) => ExportQrPng();
        }

        private void RenderActiveTicket()
        {
            lblBookingRefValue.Text = bookingReference;
            lblMatchTitleValue.Text = matchTitle;
            lblMatchTeamsValue.Text = $"{matchTeams}  •  {matchSport}";
            lblVenueDateValue.Text = $"Venue: {venueName}  |  Date: {matchDate}  |  Kick-off: {matchTime}";
            lblSeatingZoneValue.Text = $"Seating Zone: {seatingZone}  ({GetGateLabel(seatingZone)})";
            lblQuantityPaidValue.Text = $"Tickets Issued: {ticketQuantity}  •  Total Paid: ${amountPaid:0.00} NZD";
            lblHolderAccountValue.Text = $"Account Holder: {holderName} ({holderEmail})";
            lblQrCaption.Text = $"PASS ID: {bookingReference}";

            string qrPayload = $"{bookingReference}|{matchTitle}|{seatingZone}|QTY:{ticketQuantity}|{holderName}";
            if (currentQrBitmap != null)
            {
                currentQrBitmap.Dispose();
            }
            currentQrBitmap = GenerateQrCodeBitmap(qrPayload, 260);
            picQrCode.Image = currentQrBitmap;
        }

        private string GetGateLabel(string zone)
        {
            if (zone.IndexOf("VIP", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "VIP Lounge Gate 1";
            }
            if (zone.IndexOf("North", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "North Pavilion Gate B";
            }
            return "General Stand Gate A";
        }

        private void EnsureCurrentTicketInProfile(bool saveToDisk)
        {
            for (int i = 0; i < profileTickets.Count; i++)
            {
                if (string.Equals(profileTickets[i].BookingReference, bookingReference, StringComparison.OrdinalIgnoreCase))
                {
                    if (saveToDisk)
                    {
                        SaveProfileTicketsToCsv();
                    }
                    return;
                }
            }

            profileTickets.Insert(0, new IssuedTicketItem
            {
                BookingReference = bookingReference,
                MatchTitle = matchTitle,
                Teams = matchTeams,
                Sport = matchSport,
                Venue = venueName,
                Date = matchDate,
                Time = matchTime,
                SeatingZone = seatingZone,
                Quantity = ticketQuantity,
                AmountPaid = amountPaid,
                HolderName = holderName,
                HolderEmail = holderEmail
            });

            if (saveToDisk)
            {
                SaveProfileTicketsToCsv();
            }
        }

        private void RenderProfileTicketCards()
        {
            lblProfileHolderSummary.Text = $"Profile: {holderName}  •  {profileTickets.Count} Issued Digital Ticket(s)";

            flowIssuedTickets.SuspendLayout();
            flowIssuedTickets.Controls.Clear();

            for (int i = 0; i < profileTickets.Count; i++)
            {
                IssuedTicketItem item = profileTickets[i];
                bool isSelected = string.Equals(item.BookingReference, bookingReference, StringComparison.OrdinalIgnoreCase);

                Panel card = new Panel
                {
                    Size = new Size(375, 146),
                    Margin = new Padding(0, 0, 14, 0),
                    BackColor = isSelected ? colorNavyElevated : colorNavyDark,
                    Cursor = Cursors.Hand
                };
                card.Paint += (s, e) =>
                {
                    using (Pen p = new Pen(isSelected ? colorOrange : colorBorder, isSelected ? 2 : 1))
                    {
                        e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                    }
                };

                PictureBox miniQr = new PictureBox
                {
                    Location = new Point(12, 18),
                    Size = new Size(92, 92),
                    BackColor = Color.White,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = GenerateQrCodeBitmap($"{item.BookingReference}|{item.MatchTitle}|{item.SeatingZone}", 110)
                };

                Label lblRef = new Label
                {
                    Location = new Point(116, 12),
                    Size = new Size(245, 22),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = colorGold,
                    Text = $"{item.BookingReference}  •  {item.SeatingZone}"
                };

                Label lblTitle = new Label
                {
                    Location = new Point(116, 36),
                    Size = new Size(245, 22),
                    Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = item.MatchTitle
                };

                Label lblSub = new Label
                {
                    Location = new Point(116, 60),
                    Size = new Size(245, 38),
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = colorTextMuted,
                    Text = $"{item.Venue}\n{item.Date} {item.Time} • {item.Quantity} Ticket(s)"
                };

                Button btnInspect = new Button
                {
                    Location = new Point(116, 104),
                    Size = new Size(245, 28),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = isSelected ? colorOrange : colorNavyCard,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Text = isSelected ? "Viewing QR Pass" : "Open Digital Pass"
                };
                btnInspect.FlatAppearance.BorderSize = 0;
                btnInspect.Click += (s, e) =>
                {
                    bookingReference = item.BookingReference;
                    matchTitle = item.MatchTitle;
                    matchTeams = item.Teams;
                    matchSport = item.Sport;
                    venueName = item.Venue;
                    matchDate = item.Date;
                    matchTime = item.Time;
                    seatingZone = item.SeatingZone;
                    ticketQuantity = item.Quantity;
                    amountPaid = item.AmountPaid;
                    holderName = item.HolderName;
                    holderEmail = item.HolderEmail;

                    RenderActiveTicket();
                    RenderProfileTicketCards();
                };

                card.Controls.AddRange(new Control[] { miniQr, lblRef, lblTitle, lblSub, btnInspect });
                flowIssuedTickets.Controls.Add(card);
            }

            flowIssuedTickets.ResumeLayout(true);
        }

        private Bitmap GenerateQrCodeBitmap(string payload, int pixelSize)
        {
            const int gridSize = 25;
            bool[,] modules = new bool[gridSize, gridSize];

            PlaceFinderPattern(modules, 0, 0);
            PlaceFinderPattern(modules, gridSize - 7, 0);
            PlaceFinderPattern(modules, 0, gridSize - 7);

            ulong seed = 14695981039346656037UL;
            for (int i = 0; i < payload.Length; i++)
            {
                seed ^= payload[i];
                seed *= 1099511628211UL;
            }

            for (int y = 0; y < gridSize; y++)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    if (IsInsideFinderZone(x, y, gridSize))
                    {
                        continue;
                    }

                    seed ^= (ulong)(x * 73856093 ^ y * 19349663);
                    seed = (seed << 13) | (seed >> 51);
                    seed *= 6364136223846793005UL;
                    modules[y, x] = ((seed >> 32) & 1UL) == 1UL;
                }
            }

            Bitmap bmp = new Bitmap(pixelSize, pixelSize);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.None;
                g.Clear(Color.White);

                int margin = 12;
                float cell = (pixelSize - (margin * 2f)) / gridSize;

                using (SolidBrush darkBrush = new SolidBrush(colorNavyDark))
                {
                    for (int y = 0; y < gridSize; y++)
                    {
                        for (int x = 0; x < gridSize; x++)
                        {
                            if (modules[y, x])
                            {
                                g.FillRectangle(
                                    darkBrush,
                                    margin + x * cell,
                                    margin + y * cell,
                                    (float)Math.Ceiling(cell),
                                    (float)Math.Ceiling(cell));
                            }
                        }
                    }
                }
            }

            return bmp;
        }

        private void PlaceFinderPattern(bool[,] grid, int startX, int startY)
        {
            for (int dy = 0; dy < 7; dy++)
            {
                for (int dx = 0; dx < 7; dx++)
                {
                    bool isBorder = dx == 0 || dx == 6 || dy == 0 || dy == 6;
                    bool isCenter = dx >= 2 && dx <= 4 && dy >= 2 && dy <= 4;
                    grid[startY + dy, startX + dx] = isBorder || isCenter;
                }
            }
        }

        private bool IsInsideFinderZone(int x, int y, int size)
        {
            bool topLeft = x < 8 && y < 8;
            bool topRight = x >= size - 8 && y < 8;
            bool bottomLeft = x < 8 && y >= size - 8;
            return topLeft || topRight || bottomLeft;
        }

        private void ExportQrPng()
        {
            if (currentQrBitmap == null)
            {
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Save KIWIARENA Digital QR Ticket";
                sfd.Filter = "PNG Image|*.png";
                sfd.FileName = $"KIWIARENA_{bookingReference}.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentQrBitmap.Save(sfd.FileName, ImageFormat.Png);
                    MessageBox.Show(
                        $"Digital QR pass saved to:\n{sfd.FileName}",
                        "Digital Ticket Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private string ResolveIssuedTicketsCsvPath()
        {
            string[] roots =
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Directory.GetCurrentDirectory()
            };

            for (int r = 0; r < roots.Length; r++)
            {
                DirectoryInfo current = new DirectoryInfo(roots[r]);
                for (int depth = 0; depth < 7 && current != null; depth++)
                {
                    string dataFolder = Path.Combine(current.FullName, "Data");
                    if (Directory.Exists(dataFolder))
                    {
                        return Path.Combine(dataFolder, "issued_tickets.csv");
                    }

                    string nestedData = Path.Combine(current.FullName, "KIWIARENAA", "Data");
                    if (Directory.Exists(nestedData))
                    {
                        return Path.Combine(nestedData, "issued_tickets.csv");
                    }

                    current = current.Parent;
                }
            }

            string fallbackDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(fallbackDir);
            return Path.Combine(fallbackDir, "issued_tickets.csv");
        }

        private void LoadProfileTicketsFromCsv()
        {
            profileTickets.Clear();
            string path = ResolveIssuedTicketsCsvPath();
            if (!File.Exists(path))
            {
                return;
            }

            string[] lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] cols = lines[i].Split('|');
                if (cols.Length < 12)
                {
                    continue;
                }

                int qty;
                if (!int.TryParse(cols[8], out qty))
                {
                    qty = 1;
                }

                decimal paid;
                if (!decimal.TryParse(cols[9], NumberStyles.Any, CultureInfo.InvariantCulture, out paid))
                {
                    paid = 0m;
                }

                profileTickets.Add(new IssuedTicketItem
                {
                    BookingReference = cols[0],
                    MatchTitle = cols[1],
                    Teams = cols[2],
                    Sport = cols[3],
                    Venue = cols[4],
                    Date = cols[5],
                    Time = cols[6],
                    SeatingZone = cols[7],
                    Quantity = qty,
                    AmountPaid = paid,
                    HolderName = cols[10],
                    HolderEmail = cols[11]
                });
            }
        }

        private void SaveProfileTicketsToCsv()
        {
            string path = ResolveIssuedTicketsCsvPath();
            List<string> lines = new List<string>
            {
                "BookingReference|MatchTitle|Teams|Sport|Venue|Date|Time|SeatingZone|Quantity|AmountPaid|HolderName|HolderEmail"
            };

            for (int i = 0; i < profileTickets.Count; i++)
            {
                IssuedTicketItem t = profileTickets[i];
                lines.Add(string.Join("|", new[]
                {
                    SanitizePipe(t.BookingReference),
                    SanitizePipe(t.MatchTitle),
                    SanitizePipe(t.Teams),
                    SanitizePipe(t.Sport),
                    SanitizePipe(t.Venue),
                    SanitizePipe(t.Date),
                    SanitizePipe(t.Time),
                    SanitizePipe(t.SeatingZone),
                    t.Quantity.ToString(CultureInfo.InvariantCulture),
                    t.AmountPaid.ToString("0.00", CultureInfo.InvariantCulture),
                    SanitizePipe(t.HolderName),
                    SanitizePipe(t.HolderEmail)
                }));
            }

            File.WriteAllLines(path, lines);
        }

        private string SanitizePipe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "" : value.Replace("|", "/").Trim();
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

        private sealed class IssuedTicketItem
        {
            public string BookingReference { get; set; }
            public string MatchTitle { get; set; }
            public string Teams { get; set; }
            public string Sport { get; set; }
            public string Venue { get; set; }
            public string Date { get; set; }
            public string Time { get; set; }
            public string SeatingZone { get; set; }
            public int Quantity { get; set; }
            public decimal AmountPaid { get; set; }
            public string HolderName { get; set; }
            public string HolderEmail { get; set; }
        }
    }
}