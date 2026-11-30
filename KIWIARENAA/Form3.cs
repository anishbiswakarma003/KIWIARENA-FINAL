using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KIWIARENAA
{
    public partial class Form3 : Form
    {
        private static readonly HttpClient HttpClientInstance = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        private static readonly Dictionary<string, Image> ImageCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        private readonly Color colorNavyDark = Color.FromArgb(11, 19, 43);
        private readonly Color colorNavyCard = Color.FromArgb(23, 35, 69);
        private readonly Color colorNavyElevated = Color.FromArgb(30, 46, 90);
        private readonly Color colorOrange = Color.FromArgb(240, 84, 35);
        private readonly Color colorGold = Color.FromArgb(245, 158, 11);
        private readonly Color colorTextMuted = Color.FromArgb(148, 163, 184);
        private readonly Color colorBorder = Color.FromArgb(51, 65, 85);

        private readonly Dictionary<string, Button> navButtons = new Dictionary<string, Button>();
        private readonly List<MatchRecord> allMatches = new List<MatchRecord>();
        private readonly List<CartItem> cartItems = new List<CartItem>();
        private readonly List<TicketRecord> purchasedTickets = new List<TicketRecord>();
        private readonly List<string> notifications = new List<string>();

        private string currentSection = "Home";
        private string selectedSportFilter = "All";
        private string selectedVenueFilter = "All";
        private string currentSearchText = string.Empty;
        private bool blackFridayActive = true;

        private string accountName = "Kiwi Fan";
        private string accountEmail = "fan@kiwiarena.co.nz";
        private string accountCity = "Auckland, New Zealand";
        private Image accountAvatar = null;

        public Form3()
        {
            InitializeComponent();
            ConfigureHttpHeaders();
            LoadMatchesFromCsv();
            LoadIssuedTicketsFromCsv();
            SeedInitialNotifications();
            BuildSidebarNavigation();
            WireTopBarEvents();
            NavigateTo("Home");
        }

        public Form3(string userName, string userEmail) : this()
        {
            if (!string.IsNullOrWhiteSpace(userName))
                accountName = userName.Trim();
            if (!string.IsNullOrWhiteSpace(userEmail))
                accountEmail = userEmail.Trim();
            UpdateNavBadges();
        }

        private void ConfigureHttpHeaders()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            if (!HttpClientInstance.DefaultRequestHeaders.UserAgent.Any())
            {
                HttpClientInstance.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                HttpClientInstance.DefaultRequestHeaders.TryAddWithoutValidation("Referer", "https://commons.wikimedia.org/");
            }
        }

        private void SeedInitialNotifications()
        {
            AddNotification("Welcome to KIWIARENA! 105 New Zealand matches are live.");
            AddNotification("🔥 Black Friday Sale active: 25% OFF eligible NZ event tickets.");
        }

        private void AddNotification(string message)
        {
            string stamp = DateTime.Now.ToString("hh:mm tt");
            notifications.Insert(0, "[" + stamp + "] " + message);
            UpdateNavBadges();
        }

        private string ResolveDataFilePath(string fileName)
        {
            string[] candidateRoots =
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Directory.GetCurrentDirectory()
            };

            foreach (string root in candidateRoots)
            {
                DirectoryInfo current = new DirectoryInfo(root);
                for (int depth = 0; depth < 7 && current != null; depth++)
                {
                    string directCandidate = Path.Combine(current.FullName, "Data", fileName);
                    if (File.Exists(directCandidate))
                    {
                        return directCandidate;
                    }

                    string nestedProjectCandidate = Path.Combine(current.FullName, "KIWIARENAA", "Data", fileName);
                    if (File.Exists(nestedProjectCandidate))
                    {
                        return nestedProjectCandidate;
                    }

                    current = current.Parent;
                }
            }

            return string.Empty;
        }

        private void LoadMatchesFromCsv()
        {
            allMatches.Clear();
            string csvPath = ResolveDataFilePath("matches.csv");

            if (string.IsNullOrWhiteSpace(csvPath) || !File.Exists(csvPath))
            {
                AddNotification("Warning: Data\\matches.csv was not found near project folder.");
                return;
            }

            string[] lines = File.ReadAllLines(csvPath);
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 14)
                {
                    continue;
                }

                int id = int.TryParse(cols[0].Trim(), out int parsedId) ? parsedId : i;
                decimal price = decimal.TryParse(cols[9].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedPrice)
                    ? parsedPrice
                    : 39.00m;

                allMatches.Add(new MatchRecord
                {
                    Id = id,
                    Sport = cols[1].Trim(),
                    Symbol = cols[2].Trim(),
                    Title = cols[3].Trim(),
                    Teams = cols[4].Trim(),
                    Venue = cols[5].Trim(),
                    City = cols[6].Trim(),
                    Date = cols[7].Trim(),
                    Time = cols[8].Trim(),
                    Price = price,
                    IsFeatured = string.Equals(cols[10].Trim(), "Yes", StringComparison.OrdinalIgnoreCase),
                    HighlightPlayer = cols[11].Trim(),
                    ImageUrl = cols[12].Trim(),
                    PlayerImageUrl = cols[13].Trim()
                });
            }
        }

        private void LoadIssuedTicketsFromCsv()
        {
            string ticketsCsv = ResolveDataFilePath("issued_tickets.csv");
            if (string.IsNullOrWhiteSpace(ticketsCsv) || !File.Exists(ticketsCsv))
            {
                return;
            }

            purchasedTickets.Clear();
            string[] lines = File.ReadAllLines(ticketsCsv);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] cols = lines[i].Split(',');
                if (cols.Length < 7) continue;

                int qty = int.TryParse(cols[4].Trim(), out int parsedQty) ? parsedQty : 1;
                decimal total = decimal.TryParse(cols[5].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedTotal) ? parsedTotal : 0m;

                purchasedTickets.Add(new TicketRecord
                {
                    TicketCode = cols[0].Trim(),
                    MatchTitle = cols[1].Trim(),
                    Venue = cols[2].Trim(),
                    SeatingZone = cols[3].Trim(),
                    Quantity = qty,
                    TotalPaid = total,
                    PurchasedAt = cols[6].Trim()
                });
            }
        }

        // ==================== FULL END-TO-END NAVIGATION WIRING ====================
        private decimal GetEffectivePrice(MatchRecord match)
        {
            return blackFridayActive ? Math.Round(match.Price * 0.75m, 2) : match.Price;
        }

        private void OpenSeatSelectionForMatch(MatchRecord match)
        {
            if (match == null) return;

            decimal effectivePrice = GetEffectivePrice(match);
            AddNotification($"Opening stadium map for {match.Title} ({match.Venue})...");

            try
            {
                using (Form4 seatForm = new Form4(
                    match.Title,
                    match.Teams,
                    match.Sport,
                    match.Venue,
                    match.City,
                    match.Date,
                    match.Time,
                    match.HighlightPlayer,
                    effectivePrice))
                {
                    seatForm.ShowDialog(this);
                }
            }
            catch
            {
                using (Form4 seatForm = new Form4())
                {
                    seatForm.ShowDialog(this);
                }
            }

            LoadIssuedTicketsFromCsv();
            UpdateNavBadges();
            if (currentSection == "My Tickets")
            {
                NavigateTo("My Tickets");
            }
        }

        private void OpenAdvancedSearchForm()
        {
            using (Form8 searchForm = new Form8())
            {
                searchForm.ShowDialog(this);
            }

            LoadIssuedTicketsFromCsv();
            UpdateNavBadges();
        }

        private void OpenQrTicketViewer()
        {
            using (Form7 ticketForm = new Form7())
            {
                ticketForm.ShowDialog(this);
            }
        }

        private void OpenCheckoutForCartItem(CartItem item)
        {
            if (item == null) return;

            decimal subtotal = Math.Round(item.UnitPrice * item.Quantity, 2);
            decimal discount = blackFridayActive ? Math.Round(subtotal * 0.25m, 2) : 0m;
            decimal bookingFee = Math.Round((subtotal - discount) * 0.05m, 2);

            using (Form6 paymentForm = new Form6(
                item.Match.Title,
                $"{item.Match.Venue}, {item.Match.City}",
                "General Stand",
                item.Quantity,
                item.UnitPrice,
                discount,
                bookingFee,
                420,
                500,
                18400,
                22000))
            {
                if (paymentForm.ShowDialog(this) == DialogResult.OK || paymentForm.PaymentCompleted)
                {
                    cartItems.Remove(item);
                    LoadIssuedTicketsFromCsv();
                    AddNotification($"Payment confirmed for {item.Match.Title}!");
                    NavigateTo("My Tickets");
                }
            }
        }

        // ==================== SIDEBAR & TOP BAR ====================
        private void BuildSidebarNavigation()
        {
            flowNavButtons.Controls.Clear();
            navButtons.Clear();

            string[] sections =
            {
                "Home",
                "Sports",
                "Matches",
                "Advanced Search",
                "My Cart",
                "My Tickets",
                "Notifications",
                "My Account"
            };

            string[] icons =
            {
                "🏠",
                "🏆",
                "🎟️",
                "🔍",
                "🛒",
                "🎫",
                "🔔",
                "👤"
            };

            for (int i = 0; i < sections.Length; i++)
            {
                string sec = sections[i];
                Button btn = new Button
                {
                    Size = new Size(220, 42),
                    Margin = new Padding(0, 0, 0, 5),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = colorNavyDark,
                    Cursor = Cursors.Hand,
                    Tag = sec,
                    Text = "  " + icons[i] + "   " + sec
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) =>
                {
                    if (sec == "Advanced Search")
                    {
                        OpenAdvancedSearchForm();
                    }
                    else
                    {
                        NavigateTo(sec);
                    }
                };

                flowNavButtons.Controls.Add(btn);
                navButtons[sec] = btn;
            }

            UpdateNavBadges();
        }

        private void UpdateNavBadges()
        {
            int cartCount = cartItems.Sum(x => x.Quantity);
            int ticketCount = purchasedTickets.Sum(x => x.Quantity);
            int notifCount = notifications.Count;

            if (navButtons.ContainsKey("My Cart"))
            {
                navButtons["My Cart"].Text = cartCount > 0
                    ? $"  🛒   My Cart ({cartCount})"
                    : "  🛒   My Cart";
            }

            if (navButtons.ContainsKey("My Tickets"))
            {
                navButtons["My Tickets"].Text = ticketCount > 0
                    ? $"  🎫   My Tickets ({ticketCount})"
                    : "  🎫   My Tickets";
            }

            if (navButtons.ContainsKey("Notifications"))
            {
                navButtons["Notifications"].Text = notifCount > 0
                    ? $"  🔔   Notifications ({notifCount})"
                    : "  🔔   Notifications";
            }

            lblSidebarUser.Text = $"{accountName} • {allMatches.Count} NZ Matches";
        }

        private void WireTopBarEvents()
        {
            btnQuickSearch.Click += (s, e) =>
            {
                currentSearchText = txtQuickSearch.Text.Trim();
                if (string.IsNullOrWhiteSpace(currentSearchText))
                {
                    OpenAdvancedSearchForm();
                }
                else
                {
                    NavigateTo("Matches");
                }
            };

            txtQuickSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    currentSearchText = txtQuickSearch.Text.Trim();
                    NavigateTo("Matches");
                }
            };

            btnBlackFridayBadge.Click += (s, e) =>
            {
                blackFridayActive = !blackFridayActive;
                btnBlackFridayBadge.Text = blackFridayActive
                    ? "🔥 Black Friday 25% OFF"
                    : "Black Friday OFF (Click)";
                btnBlackFridayBadge.BackColor = blackFridayActive ? colorGold : colorNavyElevated;
                btnBlackFridayBadge.ForeColor = blackFridayActive ? colorNavyDark : Color.White;
                AddNotification(blackFridayActive
                    ? "Black Friday 25% discount enabled on tickets."
                    : "Black Friday 25% discount paused.");
                NavigateTo(currentSection);
            };
        }

        private void NavigateTo(string section)
        {
            currentSection = section;

            foreach (KeyValuePair<string, Button> kvp in navButtons)
            {
                bool active = string.Equals(kvp.Key, section, StringComparison.OrdinalIgnoreCase);
                kvp.Value.BackColor = active ? colorOrange : colorNavyDark;
                kvp.Value.ForeColor = Color.White;
            }

            panelContentHost.SuspendLayout();
            panelContentHost.Controls.Clear();

            switch (section)
            {
                case "Home":
                    lblPageTitle.Text = "Home";
                    lblPageSubtitle.Text = "Featured matches, Upcoming Fixtures, Blogs & News, Highlights, Players & Black Friday Sale";
                    BuildHomeView();
                    break;

                case "Sports":
                    lblPageTitle.Text = "New Zealand Sports";
                    lblPageSubtitle.Text = "Explore all sports across Aotearoa with icons and click any sport to view matches";
                    BuildSportsView();
                    break;

                case "Matches":
                    lblPageTitle.Text = "All New Zealand Matches";
                    lblPageSubtitle.Text = $"Browse {allMatches.Count} matches — search and filter by sport, venue/city, or match name";
                    BuildMatchesView();
                    break;

                case "My Cart":
                    lblPageTitle.Text = "My Cart";
                    lblPageSubtitle.Text = "Review your selected unpurchased tickets before checkout";
                    BuildCartView();
                    break;

                case "My Tickets":
                    lblPageTitle.Text = "My Tickets";
                    lblPageSubtitle.Text = "Your confirmed and purchased KIWIARENA match tickets & QR passes";
                    BuildTicketsView();
                    break;

                case "Notifications":
                    lblPageTitle.Text = "Notifications";
                    lblPageSubtitle.Text = "Real-time activity updates for tickets, cart, sales, and profile";
                    BuildNotificationsView();
                    break;

                case "My Account":
                    lblPageTitle.Text = "My Account";
                    lblPageSubtitle.Text = "Manage your profile details, edit your name, and upload your profile photo";
                    BuildAccountView();
                    break;
            }

            UpdateNavBadges();
            panelContentHost.ResumeLayout(true);
        }

        // ==================== 1. HOME VIEW ====================
        private void BuildHomeView()
        {
            FlowLayoutPanel root = CreatePageFlowContainer();

            Panel bfBanner = new Panel
            {
                Size = new Size(1180, 110),
                Margin = new Padding(0, 0, 0, 18),
                BackColor = blackFridayActive ? Color.FromArgb(124, 45, 18) : colorNavyCard
            };
            bfBanner.Paint += (s, e) =>
            {
                using (Pen p = new Pen(blackFridayActive ? colorGold : colorBorder, 2))
                {
                    e.Graphics.DrawRectangle(p, 1, 1, bfBanner.Width - 2, bfBanner.Height - 2);
                }
            };

            Label lblBfTitle = new Label
            {
                Location = new Point(22, 16),
                Size = new Size(760, 34),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = colorGold,
                Text = blackFridayActive
                    ? "🔥 BLACK FRIDAY SALE — 25% OFF ALL NZ MATCH TICKETS!"
                    : "BLACK FRIDAY SALE PAUSED — CLICK TO ACTIVATE 25% OFF"
            };

            Label lblBfDesc = new Label
            {
                Location = new Point(24, 54),
                Size = new Size(760, 36),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                Text = "Save 25% automatically across Rugby Union, Cricket, Football, Basketball, Netball, Rugby League, Motorsport & Tennis."
            };

            Button btnBrowseBf = new Button
            {
                Location = new Point(800, 32),
                Size = new Size(175, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorOrange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "All Matches →"
            };
            btnBrowseBf.FlatAppearance.BorderSize = 0;
            btnBrowseBf.Click += (s, e) => NavigateTo("Matches");

            Button btnAdvSearchBanner = new Button
            {
                Location = new Point(985, 32),
                Size = new Size(175, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "🔍 Filter & Date"
            };
            btnAdvSearchBanner.FlatAppearance.BorderSize = 0;
            btnAdvSearchBanner.Click += (s, e) => OpenAdvancedSearchForm();

            bfBanner.Controls.AddRange(new Control[] { lblBfTitle, lblBfDesc, btnBrowseBf, btnAdvSearchBanner });
            root.Controls.Add(bfBanner);

            // Featured Matches
            root.Controls.Add(CreateSectionHeader("⭐ Featured Matches", "Click 'Select Ticket' on any fixture to open the Stadium Seat Map"));
            FlowLayoutPanel featuredRow = new FlowLayoutPanel
            {
                Size = new Size(1200, 355),
                Margin = new Padding(0, 0, 0, 20),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            List<MatchRecord> featured = allMatches.Where(m => m.IsFeatured).Take(4).ToList();
            foreach (MatchRecord m in featured)
            {
                featuredRow.Controls.Add(CreateMatchCard(m));
            }
            root.Controls.Add(featuredRow);

            // Upcoming Matches Section
            root.Controls.Add(CreateSectionHeader("📅 Upcoming Matches", "Next scheduled fixtures across Aotearoa stadiums — book seats now"));
            FlowLayoutPanel upcomingRow = new FlowLayoutPanel
            {
                Size = new Size(1200, 355),
                Margin = new Padding(0, 0, 0, 20),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            List<MatchRecord> upcoming = allMatches
                .Where(m => !featured.Any(f => f.Id == m.Id))
                .Take(4)
                .ToList();

            foreach (MatchRecord m in upcoming)
            {
                upcomingRow.Controls.Add(CreateMatchCard(m));
            }
            root.Controls.Add(upcomingRow);

            // Highlight Players
            root.Controls.Add(CreateSectionHeader("🌟 Highlight Players", "Star athletes lighting up New Zealand arenas & stadiums"));
            FlowLayoutPanel playersRow = new FlowLayoutPanel
            {
                Size = new Size(1200, 225),
                Margin = new Padding(0, 0, 0, 20),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            List<MatchRecord> playerShowcases = allMatches
                .GroupBy(m => m.HighlightPlayer)
                .Select(g => g.First())
                .Take(5)
                .ToList();

            foreach (MatchRecord m in playerShowcases)
            {
                playersRow.Controls.Add(CreatePlayerCard(m));
            }
            root.Controls.Add(playersRow);

            // Highlights & Blogs/News
            FlowLayoutPanel infoRow = new FlowLayoutPanel
            {
                Size = new Size(1200, 260),
                Margin = new Padding(0, 0, 0, 20),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            infoRow.Controls.Add(CreateHighlightMatchesBox());
            infoRow.Controls.Add(CreateBlogsNewsBox());
            root.Controls.Add(infoRow);

            root.Controls.Add(CreateAboutKiwiArenaBox());

            panelContentHost.Controls.Add(root);
        }

        private Panel CreateHighlightMatchesBox()
        {
            Panel box = new Panel
            {
                Size = new Size(585, 245),
                Margin = new Padding(0, 0, 16, 0),
                BackColor = colorNavyCard
            };
            box.Paint += DrawCardBorder;

            Label title = new Label
            {
                Location = new Point(18, 14),
                Size = new Size(540, 28),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = colorGold,
                Text = "⚡ Highlight Matches (Click to Select Seats)"
            };
            box.Controls.Add(title);

            List<MatchRecord> topHighlights = allMatches.Where(m => m.IsFeatured).Skip(4).Take(4).ToList();
            int y = 50;
            foreach (MatchRecord m in topHighlights)
            {
                MatchRecord captured = m;
                Label row = new Label
                {
                    Location = new Point(18, y),
                    Size = new Size(548, 40),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand,
                    Text = $"{m.Symbol} {m.Title} ({m.Teams}) — {m.Venue}, {m.City} [{m.Date}]"
                };
                row.Click += (s, e) => OpenSeatSelectionForMatch(captured);
                box.Controls.Add(row);
                y += 45;
            }

            return box;
        }

        private Panel CreateBlogsNewsBox()
        {
            Panel box = new Panel
            {
                Size = new Size(580, 245),
                Margin = new Padding(0),
                BackColor = colorNavyCard
            };
            box.Paint += DrawCardBorder;

            Label title = new Label
            {
                Location = new Point(18, 14),
                Size = new Size(540, 28),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = colorOrange,
                Text = "📰 Blogs & News"
            };
            box.Controls.Add(title);

            string[] newsItems =
            {
                "• Eden Park & Sky Stadium announce expanded fan zones for summer fixtures.",
                "• Super Rugby Pacific & A-League NZ derby ticket demand surges nationwide.",
                "• ASB Classic & Summer T20 fixtures bring top international stars to NZ.",
                "• Digital matchday pass tips: instant QR access inside My Tickets."
            };

            int y = 52;
            foreach (string item in newsItems)
            {
                Label lbl = new Label
                {
                    Location = new Point(18, y),
                    Size = new Size(542, 42),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(226, 232, 240),
                    Text = item
                };
                box.Controls.Add(lbl);
                y += 45;
            }

            return box;
        }

        private Panel CreateAboutKiwiArenaBox()
        {
            Panel box = new Panel
            {
                Size = new Size(1180, 145),
                Margin = new Padding(0, 0, 0, 24),
                BackColor = colorNavyCard
            };
            box.Paint += DrawCardBorder;

            PictureBox picBadge = new PictureBox
            {
                Location = new Point(18, 18),
                Size = new Size(110, 108),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            picBadge.Image = CreateFallbackSportsGraphic("KIWI", "ARENA", "🏟️", colorOrange);

            Label lblHeading = new Label
            {
                Location = new Point(146, 18),
                Size = new Size(980, 30),
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = "About KIWIARENA App"
            };

            Label lblBody = new Label
            {
                Location = new Point(146, 52),
                Size = new Size(1005, 75),
                Font = new Font("Segoe UI", 9.8F),
                ForeColor = colorTextMuted,
                Text = "KIWIARENA is your all-in-one New Zealand sports ticketing and matchday companion. Browse 105+ fixtures across Rugby Union, Cricket, Football, Basketball, Netball, Rugby League, Motorsport, and Tennis, pick interactive stadium seats, pay securely, and scan your QR ticket at the gate."
            };

            box.Controls.AddRange(new Control[] { picBadge, lblHeading, lblBody });
            return box;
        }

        // ==================== 2. SPORTS VIEW ====================
        private void BuildSportsView()
        {
            FlowLayoutPanel root = CreatePageFlowContainer();
            root.Controls.Add(CreateSectionHeader("🏆 All New Zealand Sports", "Select any sport card to filter matches for that sport"));

            var sportsList = new[]
            {
                new { Name = "Rugby Union", Symbol = "🏉", Desc = "Super Rugby Pacific, All Blacks, Black Ferns & NPC", Color = Color.FromArgb(15, 23, 42) },
                new { Name = "Cricket", Symbol = "🏏", Desc = "Black Caps, White Ferns, Super Smash & Test Series", Color = Color.FromArgb(20, 83, 45) },
                new { Name = "Football", Symbol = "⚽", Desc = "Auckland FC, Wellington Phoenix, All Whites & Cups", Color = Color.FromArgb(30, 58, 138) },
                new { Name = "Basketball", Symbol = "🏀", Desc = "NZ Breakers, Tall Blacks, Tall Ferns & NZNBL", Color = Color.FromArgb(124, 45, 18) },
                new { Name = "Netball", Symbol = "🏐", Desc = "Silver Ferns, ANZ Premiership & Constellation Cup", Color = Color.FromArgb(131, 24, 67) },
                new { Name = "Rugby League", Symbol = "🏈", Desc = "NZ Warriors, NZ Kiwis & Kiwi Ferns fixtures", Color = Color.FromArgb(88, 28, 135) },
                new { Name = "Motorsport", Symbol = "🏎️", Desc = "Taupo 400, NZ Grand Prix, Highlands & D1NZ", Color = Color.FromArgb(127, 29, 29) },
                new { Name = "Tennis", Symbol = "🎾", Desc = "ASB Classic ATP/WTA, Davis Cup & NZ Opens", Color = Color.FromArgb(19, 78, 74) }
            };

            FlowLayoutPanel grid = new FlowLayoutPanel
            {
                Size = new Size(1200, 620),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            foreach (var sp in sportsList)
            {
                int matchCount = allMatches.Count(m => string.Equals(m.Sport, sp.Name, StringComparison.OrdinalIgnoreCase));

                Panel card = new Panel
                {
                    Size = new Size(280, 255),
                    Margin = new Padding(0, 0, 16, 16),
                    BackColor = colorNavyCard,
                    Cursor = Cursors.Hand
                };
                card.Paint += DrawCardBorder;

                PictureBox iconPic = new PictureBox
                {
                    Location = new Point(16, 16),
                    Size = new Size(74, 74),
                    SizeMode = PictureBoxSizeMode.Zoom
                };
                iconPic.Image = CreateFallbackSportsGraphic(sp.Name, sp.Symbol, sp.Symbol, sp.Color);

                Label lblCount = new Label
                {
                    Location = new Point(104, 24),
                    Size = new Size(155, 24),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = colorGold,
                    Text = $"{matchCount} Matches"
                };

                Label lblName = new Label
                {
                    Location = new Point(16, 100),
                    Size = new Size(248, 28),
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = $"{sp.Symbol}  {sp.Name}"
                };

                Label lblDesc = new Label
                {
                    Location = new Point(16, 132),
                    Size = new Size(248, 56),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = colorTextMuted,
                    Text = sp.Desc
                };

                Button btnViewSport = new Button
                {
                    Location = new Point(16, 198),
                    Size = new Size(248, 38),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = colorOrange,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Text = $"View {sp.Name} →"
                };
                btnViewSport.FlatAppearance.BorderSize = 0;
                btnViewSport.Click += (s, e) =>
                {
                    selectedSportFilter = sp.Name;
                    NavigateTo("Matches");
                };

                card.Controls.AddRange(new Control[] { iconPic, lblCount, lblName, lblDesc, btnViewSport });
                grid.Controls.Add(card);
            }

            root.Controls.Add(grid);
            panelContentHost.Controls.Add(root);
        }

        // ==================== 3. MATCHES VIEW ====================
        private void BuildMatchesView()
        {
            panelContentHost.AutoScroll = true;

            Panel pageHost = new Panel
            {
                Location = new Point(14, 14),
                MinimumSize = new Size(1124, 0),
                MaximumSize = new Size(1124, 0),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent
            };

            Panel filterBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1124, 72),
                BackColor = colorNavyCard
            };
            filterBar.Paint += DrawCardBorder;

            TextBox txtMatchSearch = new TextBox
            {
                Location = new Point(14, 19),
                Size = new Size(235, 32),
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Text = currentSearchText
            };

            ComboBox cmbSport = new ComboBox
            {
                Location = new Point(259, 19),
                Size = new Size(170, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            cmbSport.Items.Add("All");
            foreach (string sName in allMatches.Select(m => m.Sport).Distinct().OrderBy(x => x))
            {
                cmbSport.Items.Add(sName);
            }
            cmbSport.SelectedItem = cmbSport.Items.Contains(selectedSportFilter) ? selectedSportFilter : "All";

            ComboBox cmbVenue = new ComboBox
            {
                Location = new Point(439, 19),
                Size = new Size(225, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            cmbVenue.Items.Add("All");
            foreach (string vName in allMatches.Select(m => $"{m.Venue} ({m.City})").Distinct().OrderBy(x => x))
            {
                cmbVenue.Items.Add(vName);
            }
            cmbVenue.SelectedItem = cmbVenue.Items.Contains(selectedVenueFilter) ? selectedVenueFilter : "All";

            Button btnApplyFilter = new Button
            {
                Location = new Point(674, 19),
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorOrange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Filter Matches"
            };
            btnApplyFilter.FlatAppearance.BorderSize = 0;

            Button btnResetFilter = new Button
            {
                Location = new Point(802, 19),
                Size = new Size(105, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Reset"
            };
            btnResetFilter.FlatAppearance.BorderSize = 0;

            Button btnOpenForm8 = new Button
            {
                Location = new Point(915, 19),
                Size = new Size(195, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorGold,
                ForeColor = colorNavyDark,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "🔍 Date & Venue Search"
            };
            btnOpenForm8.FlatAppearance.BorderSize = 0;
            btnOpenForm8.Click += (s, e) => OpenAdvancedSearchForm();

            filterBar.Controls.AddRange(new Control[] { txtMatchSearch, cmbSport, cmbVenue, btnApplyFilter, btnResetFilter, btnOpenForm8 });

            Label lblCountHeader = new Label
            {
                Location = new Point(0, 84),
                Size = new Size(1124, 28),
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = $"Showing {allMatches.Count} of {allMatches.Count} Matches"
            };

            Label lblCountSub = new Label
            {
                Location = new Point(0, 114),
                Size = new Size(1124, 22),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = colorTextMuted,
                Text = "4-column match grid — scroll vertically to browse matches, click 'Select Ticket' for seats, or '+ Cart' to save"
            };

            // Strictly 4 cards wide: (4 * 272px) + (3 * 12px gaps) = 1124px; grows vertically
            FlowLayoutPanel resultsGrid = new FlowLayoutPanel
            {
                Location = new Point(0, 144),
                MinimumSize = new Size(1124, 0),
                MaximumSize = new Size(1124, 0),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0),
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };

            Action renderFilteredMatches = () =>
            {
                currentSearchText = txtMatchSearch.Text.Trim();
                txtQuickSearch.Text = currentSearchText;
                selectedSportFilter = cmbSport.SelectedItem?.ToString() ?? "All";
                selectedVenueFilter = cmbVenue.SelectedItem?.ToString() ?? "All";

                IEnumerable<MatchRecord> query = allMatches;

                if (!string.Equals(selectedSportFilter, "All", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(m => string.Equals(m.Sport, selectedSportFilter, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.Equals(selectedVenueFilter, "All", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(m => string.Equals($"{m.Venue} ({m.City})", selectedVenueFilter, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(currentSearchText))
                {
                    query = query.Where(m =>
                        m.Title.IndexOf(currentSearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        m.Teams.IndexOf(currentSearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        m.Venue.IndexOf(currentSearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        m.City.IndexOf(currentSearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        m.Sport.IndexOf(currentSearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        m.HighlightPlayer.IndexOf(currentSearchText, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                List<MatchRecord> filtered = query.ToList();
                lblCountHeader.Text = $"Showing {filtered.Count} of {allMatches.Count} Matches";

                resultsGrid.SuspendLayout();
                resultsGrid.Controls.Clear();
                for (int idx = 0; idx < filtered.Count; idx++)
                {
                    bool isFourthInRow = ((idx + 1) % 4 == 0);
                    Panel card = CreateMatchCard(filtered[idx]);
                    card.Width = 272;
                    card.Margin = new Padding(0, 0, isFourthInRow ? 0 : 12, 12);
                    resultsGrid.Controls.Add(card);
                }
                resultsGrid.ResumeLayout(true);
            };

            btnApplyFilter.Click += (s, e) => renderFilteredMatches();
            txtMatchSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    renderFilteredMatches();
                }
            };
            btnResetFilter.Click += (s, e) =>
            {
                txtMatchSearch.Text = string.Empty;
                cmbSport.SelectedItem = "All";
                cmbVenue.SelectedItem = "All";
                renderFilteredMatches();
            };

            pageHost.Controls.AddRange(new Control[] { filterBar, lblCountHeader, lblCountSub, resultsGrid });
            panelContentHost.Controls.Add(pageHost);
            renderFilteredMatches();
        }

        // ==================== 4. MY CART VIEW ====================
        private void BuildCartView()
        {
            FlowLayoutPanel root = CreatePageFlowContainer();

            if (cartItems.Count == 0)
            {
                Panel emptyBox = new Panel
                {
                    Size = new Size(1180, 180),
                    BackColor = colorNavyCard
                };
                emptyBox.Paint += DrawCardBorder;

                Label lblEmpty = new Label
                {
                    Location = new Point(24, 30),
                    Size = new Size(900, 32),
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = "Your cart is currently empty."
                };

                Label lblSub = new Label
                {
                    Location = new Point(24, 68),
                    Size = new Size(900, 26),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = colorTextMuted,
                    Text = "Browse matches and click 'Select Ticket' for interactive seats or '+ Cart' to save fixtures here."
                };

                Button btnGoMatches = new Button
                {
                    Location = new Point(24, 112),
                    Size = new Size(200, 42),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = colorOrange,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Text = "Browse Matches →"
                };
                btnGoMatches.FlatAppearance.BorderSize = 0;
                btnGoMatches.Click += (s, e) => NavigateTo("Matches");

                emptyBox.Controls.AddRange(new Control[] { lblEmpty, lblSub, btnGoMatches });
                root.Controls.Add(emptyBox);
                panelContentHost.Controls.Add(root);
                return;
            }

            foreach (CartItem item in cartItems.ToList())
            {
                CartItem captured = item;
                Panel row = new Panel
                {
                    Size = new Size(1180, 96),
                    Margin = new Padding(0, 0, 0, 12),
                    BackColor = colorNavyCard
                };
                row.Paint += DrawCardBorder;

                Label lblTitle = new Label
                {
                    Location = new Point(20, 14),
                    Size = new Size(560, 28),
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = $"{captured.Match.Symbol} {captured.Match.Title} ({captured.Match.Teams})"
                };

                Label lblMeta = new Label
                {
                    Location = new Point(20, 48),
                    Size = new Size(560, 24),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = colorTextMuted,
                    Text = $"📍 {captured.Match.Venue}, {captured.Match.City}  •  📅 {captured.Match.Date} {captured.Match.Time}  •  Qty: {captured.Quantity}"
                };

                Label lblLinePrice = new Label
                {
                    Location = new Point(600, 30),
                    Size = new Size(150, 32),
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = colorGold,
                    Text = $"NZ${captured.Subtotal:0.00}"
                };

                Button btnPickSeats = new Button
                {
                    Location = new Point(765, 26),
                    Size = new Size(155, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = colorNavyElevated,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Text = "Select Seats"
                };
                btnPickSeats.FlatAppearance.BorderSize = 0;
                btnPickSeats.Click += (s, e) => OpenSeatSelectionForMatch(captured.Match);

                Button btnPayNow = new Button
                {
                    Location = new Point(930, 26),
                    Size = new Size(145, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = colorOrange,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Text = "Pay Now →"
                };
                btnPayNow.FlatAppearance.BorderSize = 0;
                btnPayNow.Click += (s, e) => OpenCheckoutForCartItem(captured);

                Button btnRemove = new Button
                {
                    Location = new Point(1085, 26),
                    Size = new Size(75, 40),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(127, 29, 29),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Text = "Remove"
                };
                btnRemove.FlatAppearance.BorderSize = 0;
                btnRemove.Click += (s, e) =>
                {
                    cartItems.Remove(captured);
                    NavigateTo("My Cart");
                };

                row.Controls.AddRange(new Control[] { lblTitle, lblMeta, lblLinePrice, btnPickSeats, btnPayNow, btnRemove });
                root.Controls.Add(row);
            }

            panelContentHost.Controls.Add(root);
        }

        // ==================== 5. MY TICKETS VIEW ====================
        private void BuildTicketsView()
        {
            LoadIssuedTicketsFromCsv();
            FlowLayoutPanel root = CreatePageFlowContainer();

            Panel topTicketBar = new Panel
            {
                Size = new Size(1180, 68),
                Margin = new Padding(0, 0, 0, 16),
                BackColor = colorNavyCard
            };
            topTicketBar.Paint += DrawCardBorder;

            Label lblInfo = new Label
            {
                Location = new Point(20, 20),
                Size = new Size(820, 28),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = $"🎫 Issued Digital Tickets ({purchasedTickets.Count} Passes)"
            };

            Button btnOpenQrHub = new Button
            {
                Location = new Point(920, 14),
                Size = new Size(240, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorOrange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Open Full QR Pass Viewer"
            };
            btnOpenQrHub.FlatAppearance.BorderSize = 0;
            btnOpenQrHub.Click += (s, e) => OpenQrTicketViewer();

            topTicketBar.Controls.AddRange(new Control[] { lblInfo, btnOpenQrHub });
            root.Controls.Add(topTicketBar);

            if (purchasedTickets.Count == 0)
            {
                Label lblNone = new Label
                {
                    Size = new Size(900, 40),
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = colorTextMuted,
                    Text = "No purchased tickets yet. Click 'Select Ticket' on any match to book seats and generate your QR ticket!"
                };
                root.Controls.Add(lblNone);
            }
            else
            {
                foreach (TicketRecord t in purchasedTickets)
                {
                    Panel card = new Panel
                    {
                        Size = new Size(1180, 96),
                        Margin = new Padding(0, 0, 0, 12),
                        BackColor = colorNavyCard
                    };
                    card.Paint += DrawCardBorder;

                    Label lblCode = new Label
                    {
                        Location = new Point(20, 14),
                        Size = new Size(760, 28),
                        Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                        ForeColor = colorGold,
                        Text = $"[{t.TicketCode}]  {t.MatchTitle}"
                    };

                    Label lblDetails = new Label
                    {
                        Location = new Point(20, 48),
                        Size = new Size(760, 24),
                        Font = new Font("Segoe UI", 9.5F),
                        ForeColor = Color.White,
                        Text = $"📍 {t.Venue}  •  Zone: {t.SeatingZone}  •  Qty: {t.Quantity}  •  Paid: NZ${t.TotalPaid:0.00}  •  Issued: {t.PurchasedAt}"
                    };

                    Button btnViewQr = new Button
                    {
                        Location = new Point(960, 26),
                        Size = new Size(195, 42),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = colorOrange,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Text = "Show QR Ticket →"
                    };
                    btnViewQr.FlatAppearance.BorderSize = 0;
                    btnViewQr.Click += (s, e) => OpenQrTicketViewer();

                    card.Controls.AddRange(new Control[] { lblCode, lblDetails, btnViewQr });
                    root.Controls.Add(card);
                }
            }

            panelContentHost.Controls.Add(root);
        }

        // ==================== 6. NOTIFICATIONS VIEW ====================
        private void BuildNotificationsView()
        {
            FlowLayoutPanel root = CreatePageFlowContainer();
            foreach (string msg in notifications)
            {
                Panel item = new Panel
                {
                    Size = new Size(1180, 56),
                    Margin = new Padding(0, 0, 0, 10),
                    BackColor = colorNavyCard
                };
                item.Paint += DrawCardBorder;

                Label lbl = new Label
                {
                    Location = new Point(18, 16),
                    Size = new Size(1140, 24),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.White,
                    Text = "🔔  " + msg
                };
                item.Controls.Add(lbl);
                root.Controls.Add(item);
            }
            panelContentHost.Controls.Add(root);
        }

        // ==================== 7. MY ACCOUNT VIEW ====================
        private void BuildAccountView()
        {
            FlowLayoutPanel root = CreatePageFlowContainer();
            Panel card = new Panel
            {
                Size = new Size(1180, 320),
                BackColor = colorNavyCard
            };
            card.Paint += DrawCardBorder;

            PictureBox picAvatar = new PictureBox
            {
                Location = new Point(26, 26),
                Size = new Size(120, 120),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = accountAvatar ?? CreateFallbackSportsGraphic(accountName, "NZ FAN", "👤", colorOrange)
            };

            Button btnUploadPhoto = new Button
            {
                Location = new Point(26, 158),
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Upload Photo"
            };
            btnUploadPhoto.FlatAppearance.BorderSize = 0;

            TextBox txtName = new TextBox
            {
                Location = new Point(180, 46),
                Size = new Size(360, 30),
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F),
                Text = accountName
            };

            TextBox txtEmail = new TextBox
            {
                Location = new Point(180, 106),
                Size = new Size(360, 30),
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F),
                Text = accountEmail
            };

            TextBox txtCity = new TextBox
            {
                Location = new Point(180, 166),
                Size = new Size(360, 30),
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F),
                Text = accountCity
            };

            Button btnSaveProfile = new Button
            {
                Location = new Point(180, 224),
                Size = new Size(180, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorOrange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Save Profile"
            };
            btnSaveProfile.FlatAppearance.BorderSize = 0;

            btnUploadPhoto.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        accountAvatar = Image.FromFile(ofd.FileName);
                        picAvatar.Image = accountAvatar;
                        AddNotification("Profile avatar updated.");
                    }
                }
            };

            btnSaveProfile.Click += (s, e) =>
            {
                accountName = string.IsNullOrWhiteSpace(txtName.Text) ? accountName : txtName.Text.Trim();
                accountEmail = string.IsNullOrWhiteSpace(txtEmail.Text) ? accountEmail : txtEmail.Text.Trim();
                accountCity = string.IsNullOrWhiteSpace(txtCity.Text) ? accountCity : txtCity.Text.Trim();
                UpdateNavBadges();
                AddNotification("Account details saved.");
                MessageBox.Show("Profile updated successfully!", "KIWIARENA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            card.Controls.AddRange(new Control[] { picAvatar, btnUploadPhoto, txtName, txtEmail, txtCity, btnSaveProfile });
            root.Controls.Add(card);
            panelContentHost.Controls.Add(root);
        }

        // ==================== REUSABLE CARDS & HELPERS ====================
        private FlowLayoutPanel CreatePageFlowContainer()
        {
            return new FlowLayoutPanel
            {
                Location = new Point(20, 16),
                Size = new Size(1210, 2200),
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };
        }

        private Panel CreateSectionHeader(string title, string subtitle)
        {
            Panel header = new Panel
            {
                Size = new Size(1180, 56),
                Margin = new Padding(0, 4, 0, 10),
                BackColor = Color.Transparent
            };

            Label lblT = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(1180, 28),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = title
            };

            Label lblS = new Label
            {
                Location = new Point(0, 30),
                Size = new Size(1180, 22),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = colorTextMuted,
                Text = subtitle
            };

            header.Controls.AddRange(new Control[] { lblT, lblS });
            return header;
        }

        private Panel CreateMatchCard(MatchRecord match)
        {
            MatchRecord captured = match;
            decimal finalPrice = GetEffectivePrice(captured);

            Panel card = new Panel
            {
                Size = new Size(282, 336),
                Margin = new Padding(0, 0, 14, 14),
                BackColor = colorNavyCard
            };
            card.Paint += DrawCardBorder;

            PictureBox banner = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(262, 112),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = CreateFallbackSportsGraphic(captured.Sport, captured.Teams, captured.Symbol, colorNavyElevated)
            };
            LoadRemoteImageAsync(banner, captured.ImageUrl);

            Label lblSportTag = new Label
            {
                Location = new Point(12, 128),
                Size = new Size(258, 20),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = colorGold,
                Text = $"{captured.Symbol} {captured.Sport.ToUpperInvariant()}"
            };

            Label lblTitle = new Label
            {
                Location = new Point(12, 150),
                Size = new Size(258, 42),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = $"{captured.Title}: {captured.Teams}"
            };

            Label lblVenueDate = new Label
            {
                Location = new Point(12, 196),
                Size = new Size(258, 38),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = colorTextMuted,
                Text = $"📍 {captured.Venue}, {captured.City}\n📅 {captured.Date} • {captured.Time}"
            };

            Label lblPrice = new Label
            {
                Location = new Point(12, 240),
                Size = new Size(258, 24),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = colorGold,
                Text = blackFridayActive
                    ? $"NZ${finalPrice:0.00}  (25% OFF)"
                    : $"NZ${finalPrice:0.00}"
            };

            // PRIMARY ACTION: Opens Form4 (Seat Map -> Form5 Summary -> Form6 Payment -> Form7 QR)
            Button btnSelectTicket = new Button
            {
                Location = new Point(12, 274),
                Size = new Size(168, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorOrange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "Select Ticket →"
            };
            btnSelectTicket.FlatAppearance.BorderSize = 0;
            btnSelectTicket.Click += (s, e) => OpenSeatSelectionForMatch(captured);

            // SECONDARY ACTION: Saves to My Cart
            Button btnAddCart = new Button
            {
                Location = new Point(186, 274),
                Size = new Size(84, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorNavyElevated,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = "+ Cart"
            };
            btnAddCart.FlatAppearance.BorderSize = 0;
            btnAddCart.Click += (s, e) =>
            {
                CartItem existing = cartItems.FirstOrDefault(c => c.Match.Id == captured.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    cartItems.Add(new CartItem
                    {
                        Match = captured,
                        Quantity = 1,
                        UnitPrice = finalPrice
                    });
                }
                AddNotification($"Added '{captured.Title}' to My Cart.");
            };

            card.Controls.AddRange(new Control[]
            {
                banner, lblSportTag, lblTitle, lblVenueDate, lblPrice, btnSelectTicket, btnAddCart
            });
            return card;
        }

        private Panel CreatePlayerCard(MatchRecord match)
        {
            MatchRecord captured = match;
            Panel card = new Panel
            {
                Size = new Size(224, 210),
                Margin = new Padding(0, 0, 12, 12),
                BackColor = colorNavyCard,
                Cursor = Cursors.Hand
            };
            card.Paint += DrawCardBorder;

            PictureBox pic = new PictureBox
            {
                Location = new Point(12, 12),
                Size = new Size(200, 118),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = CreateFallbackSportsGraphic(captured.HighlightPlayer, captured.Sport, captured.Symbol, colorNavyElevated)
            };
            LoadRemoteImageAsync(pic, captured.PlayerImageUrl);

            Label lblName = new Label
            {
                Location = new Point(12, 138),
                Size = new Size(200, 24),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = captured.HighlightPlayer
            };

            Label lblClub = new Label
            {
                Location = new Point(12, 164),
                Size = new Size(200, 32),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = colorGold,
                Text = $"{captured.Symbol} {captured.Teams}"
            };

            card.Click += (s, e) => OpenSeatSelectionForMatch(captured);
            pic.Click += (s, e) => OpenSeatSelectionForMatch(captured);
            lblName.Click += (s, e) => OpenSeatSelectionForMatch(captured);

            card.Controls.AddRange(new Control[] { pic, lblName, lblClub });
            return card;
        }

        private async void LoadRemoteImageAsync(PictureBox target, string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            if (ImageCache.TryGetValue(url, out Image cached))
            {
                if (!target.IsDisposed) target.Image = cached;
                return;
            }

            try
            {
                byte[] bytes = await HttpClientInstance.GetByteArrayAsync(url);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    Image loaded = Image.FromStream(ms);
                    ImageCache[url] = loaded;
                    if (!target.IsDisposed)
                    {
                        target.Image = loaded;
                    }
                }
            }
            catch
            {
                // Keep clean vector sports graphic fallback
            }
        }

        private Bitmap CreateFallbackSportsGraphic(string topText, string bottomText, string symbol, Color bgColor)
        {
            Bitmap bmp = new Bitmap(280, 140);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 280, 140),
                    bgColor,
                    colorNavyDark,
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(brush, 0, 0, 280, 140);
                }

                using (Font symFont = new Font("Segoe UI Emoji", 28F, FontStyle.Bold))
                using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                using (Font subFont = new Font("Segoe UI", 9F))
                using (SolidBrush whiteBrush = new SolidBrush(Color.White))
                using (SolidBrush goldBrush = new SolidBrush(colorGold))
                {
                    g.DrawString(symbol, symFont, whiteBrush, new PointF(16, 20));
                    g.DrawString(topText, titleFont, goldBrush, new PointF(18, 82));
                    g.DrawString(bottomText, subFont, whiteBrush, new PointF(18, 106));
                }
            }
            return bmp;
        }

        private void DrawCardBorder(object sender, PaintEventArgs e)
        {
            if (sender is Control ctrl)
            {
                using (Pen p = new Pen(colorBorder, 1))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
                }
            }
        }

        private sealed class MatchRecord
        {
            public int Id { get; set; }
            public string Sport { get; set; }
            public string Symbol { get; set; }
            public string Title { get; set; }
            public string Teams { get; set; }
            public string Venue { get; set; }
            public string City { get; set; }
            public string Date { get; set; }
            public string Time { get; set; }
            public decimal Price { get; set; }
            public bool IsFeatured { get; set; }
            public string HighlightPlayer { get; set; }
            public string ImageUrl { get; set; }
            public string PlayerImageUrl { get; set; }
        }

        private sealed class CartItem
        {
            public MatchRecord Match { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Subtotal => Quantity * UnitPrice;
        }

        private sealed class TicketRecord
        {
            public string TicketCode { get; set; }
            public string MatchTitle { get; set; }
            public string Venue { get; set; }
            public string SeatingZone { get; set; }
            public int Quantity { get; set; }
            public decimal TotalPaid { get; set; }
            public string PurchasedAt { get; set; }
        }
    }
}