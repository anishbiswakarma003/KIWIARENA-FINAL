using System;
using System.Drawing;
using System.Windows.Forms;

namespace KIWIARENAA
{
    public partial class Form4 : Form
    {
        private readonly Color colorNavyCard = Color.FromArgb(23, 35, 69);
        private readonly Color colorNavyElevated = Color.FromArgb(30, 46, 90);
        private readonly Color colorOrange = Color.FromArgb(240, 84, 35);
        private readonly Color colorGold = Color.FromArgb(245, 158, 11);
        private readonly Color colorBorder = Color.FromArgb(51, 65, 85);

        private string matchTitle = "Super Rugby Pacific Opener";
        private string matchTeams = "Blues vs Crusaders";
        private string matchSport = "Rugby Union";
        private string matchVenue = "Eden Park";
        private string matchCity = "Auckland";
        private string matchDate = "2026-03-06";
        private string matchTime = "19:05";
        private string highlightPlayer = "Beauden Barrett";
        private decimal baseTicketPrice = 49.00m;

        private string selectedZoneName = "General Stand";
        private int availableSeatsInZone = 420;
        private int totalCapacityInZone = 500;
        private decimal currentZoneUnitPrice = 49.00m;

        public string SelectedZoneName => selectedZoneName;
        public int SelectedQuantity => (int)numQuantity.Value;
        public decimal SelectedTotalPrice => Math.Round(currentZoneUnitPrice * numQuantity.Value, 2);
        public bool SelectionConfirmed { get; private set; }

        public Form4()
        {
            InitializeComponent();
            BindEvents();
            PopulateMatchDetails();
            SelectZone("General Stand");
        }

        public Form4(
            string title,
            string teams,
            string sport,
            string venue,
            string city,
            string date,
            string time,
            string player,
            decimal basePrice) : this()
        {
            matchTitle = string.IsNullOrWhiteSpace(title) ? matchTitle : title;
            matchTeams = string.IsNullOrWhiteSpace(teams) ? matchTeams : teams;
            matchSport = string.IsNullOrWhiteSpace(sport) ? matchSport : sport;
            matchVenue = string.IsNullOrWhiteSpace(venue) ? matchVenue : venue;
            matchCity = string.IsNullOrWhiteSpace(city) ? matchCity : city;
            matchDate = string.IsNullOrWhiteSpace(date) ? matchDate : date;
            matchTime = string.IsNullOrWhiteSpace(time) ? matchTime : time;
            highlightPlayer = string.IsNullOrWhiteSpace(player) ? highlightPlayer : player;
            if (basePrice > 0)
            {
                baseTicketPrice = basePrice;
            }

            PopulateMatchDetails();
            SelectZone(selectedZoneName);
        }

        private void BindEvents()
        {
            panelMatchDetails.Paint += DrawPanelBorder;
            panelStadiumMap.Paint += DrawPanelBorder;
            panelZoneBooking.Paint += DrawPanelBorder;
            panelPitch.Paint += DrawPitchLines;

            btnBack.Click += (s, e) => this.Close();

            btnZoneGeneralStand.Click += (s, e) => SelectZone("General Stand");
            btnZoneVipBox.Click += (s, e) => SelectZone("VIP Box");
            btnZoneNorthStand.Click += (s, e) => SelectZone("North Pavilion");

            numQuantity.ValueChanged += (s, e) => UpdateTotalPrice();

            btnConfirmSelection.Click += (s, e) =>
            {
                int qty = (int)numQuantity.Value;
                if (qty <= 0 || qty > availableSeatsInZone)
                {
                    MessageBox.Show("Please choose a valid ticket quantity within available zone capacity.",
                        "Seating Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SelectionConfirmed = true;
                decimal subtotal = Math.Round(currentZoneUnitPrice * qty, 2);
                decimal discount = Math.Round(subtotal * 0.10m, 2);
                decimal bookingFee = Math.Round((subtotal - discount) * 0.05m, 2);

                using (Form6 paymentForm = new Form6(
                    matchTitle,
                    $"{matchVenue}, {matchCity}",
                    selectedZoneName,
                    qty,
                    currentZoneUnitPrice,
                    discount,
                    bookingFee,
                    availableSeatsInZone,
                    totalCapacityInZone,
                    18400,
                    22000))
                {
                    paymentForm.ShowDialog(this);
                    if (paymentForm.PaymentCompleted)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            };
        }

        private void PopulateMatchDetails()
        {
            lblMatchTitle.Text = matchTitle;
            lblMatchTeams.Text = $"{matchTeams}  •  {matchSport}";
            lblMatchMeta.Text = $"Venue: {matchVenue}, {matchCity}  |  Date: {matchDate}  |  Time: {matchTime}";
            lblMatchPlayer.Text = $"Highlight Player: {highlightPlayer}";
            lblBaseRate.Text = $"Base Ticket Rate: ${baseTicketPrice:0.00} NZD";
        }

        private void SelectZone(string zoneName)
        {
            selectedZoneName = zoneName;

            if (zoneName == "VIP Box")
            {
                availableSeatsInZone = 38;
                totalCapacityInZone = 50;
                currentZoneUnitPrice = Math.Round(baseTicketPrice * 2.2m, 2);
            }
            else if (zoneName == "North Pavilion")
            {
                availableSeatsInZone = 165;
                totalCapacityInZone = 220;
                currentZoneUnitPrice = Math.Round(baseTicketPrice * 1.15m, 2);
            }
            else
            {
                selectedZoneName = "General Stand";
                availableSeatsInZone = 420;
                totalCapacityInZone = 500;
                currentZoneUnitPrice = Math.Round(baseTicketPrice, 2);
            }

            UpdateZoneButtonStyles();

            lblSelectedZone.Text = $"Selected Zone: {selectedZoneName}";
            lblZoneCapacity.Text = $"Available Capacity: {availableSeatsInZone} / {totalCapacityInZone} seats";
            lblZoneRate.Text = $"Zone Ticket Price: ${currentZoneUnitPrice:0.00} NZD per ticket";

            int maxAllowed = Math.Max(1, Math.Min(20, availableSeatsInZone));
            numQuantity.Maximum = maxAllowed;
            if (numQuantity.Value > maxAllowed)
            {
                numQuantity.Value = 1;
            }

            UpdateTotalPrice();
        }

        private void UpdateZoneButtonStyles()
        {
            btnZoneGeneralStand.BackColor = selectedZoneName == "General Stand" ? colorOrange : colorNavyElevated;
            btnZoneGeneralStand.Text = $"GENERAL STAND\n${baseTicketPrice:0.00} NZD • 420 Left";

            decimal vipPrice = Math.Round(baseTicketPrice * 2.2m, 2);
            btnZoneVipBox.BackColor = selectedZoneName == "VIP Box" ? colorOrange : colorNavyElevated;
            btnZoneVipBox.Text = $"VIP BOX\n${vipPrice:0.00} NZD • 38 Left";

            decimal northPrice = Math.Round(baseTicketPrice * 1.15m, 2);
            btnZoneNorthStand.BackColor = selectedZoneName == "North Pavilion" ? colorOrange : colorNavyElevated;
            btnZoneNorthStand.Text = $"NORTH PAVILION  (${northPrice:0.00} NZD • 165 Left)";
        }

        private void UpdateTotalPrice()
        {
            lblTotalPrice.Text = $"Total: ${SelectedTotalPrice:0.00} NZD ({numQuantity.Value} ticket(s))";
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

        private void DrawPitchLines(object sender, PaintEventArgs e)
        {
            using (Pen linePen = new Pen(Color.FromArgb(190, 255, 255, 255), 2))
            using (Font f = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
            {
                e.Graphics.DrawRectangle(linePen, 16, 16, panelPitch.Width - 32, panelPitch.Height - 32);
                e.Graphics.DrawLine(linePen, panelPitch.Width / 2, 16, panelPitch.Width / 2, panelPitch.Height - 16);
                e.Graphics.DrawEllipse(linePen, (panelPitch.Width / 2) - 36, (panelPitch.Height / 2) - 36, 72, 72);
                e.Graphics.DrawString($"{matchVenue.ToUpperInvariant()} ARENA", f, b, new PointF(24, panelPitch.Height - 40));
            }
        }
    }
}