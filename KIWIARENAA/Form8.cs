using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace KIWIARENAA
{
    public partial class Form8 : Form
    {
        private readonly Color colorNavyCard = Color.FromArgb(23, 35, 69);
        private readonly Color colorNavyElevated = Color.FromArgb(30, 46, 90);
        private readonly Color colorOrange = Color.FromArgb(240, 84, 35);
        private readonly Color colorGold = Color.FromArgb(245, 158, 11);
        private readonly Color colorTextMuted = Color.FromArgb(148, 163, 184);
        private readonly Color colorBorder = Color.FromArgb(51, 65, 85);

        private readonly List<MatchItem> allMatches = new List<MatchItem>();

        public Form8()
        {
            InitializeComponent();
            BindEvents();
            LoadMatches();
            PopulateLocationFilter();
            ApplySearchAndFilters();
        }

        private void BindEvents()
        {
            panelFilterBar.Paint += DrawBorder;
            panelNoResults.Paint += DrawBorder;

            btnBack.Click += (s, e) => this.Close();
            btnSearch.Click += (s, e) => ApplySearchAndFilters();
            btnReset.Click += (s, e) => ResetFilters();

            // Dynamic filtering as user types or changes filters
            txtKeyword.TextChanged += (s, e) => ApplySearchAndFilters();
            cmbLocation.SelectedIndexChanged += (s, e) => ApplySearchAndFilters();
            chkUseDateRange.CheckedChanged += (s, e) =>
            {
                dtpFromDate.Enabled = chkUseDateRange.Checked;
                dtpToDate.Enabled = chkUseDateRange.Checked;
                ApplySearchAndFilters();
            };
            dtpFromDate.ValueChanged += (s, e) => ApplySearchAndFilters();
            dtpToDate.ValueChanged += (s, e) => ApplySearchAndFilters();
        }

        private void ResetFilters()
        {
            txtKeyword.Text = string.Empty;
            cmbLocation.SelectedIndex = 0;
            chkUseDateRange.Checked = false;
            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;
            ApplySearchAndFilters();
        }

        private string ResolveMatchesCsvPath()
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
                    string direct = Path.Combine(current.FullName, "Data", "matches.csv");
                    if (File.Exists(direct))
                    {
                        return direct;
                    }

                    string nested = Path.Combine(current.FullName, "KIWIARENAA", "Data", "matches.csv");
                    if (File.Exists(nested))
                    {
                        return nested;
                    }

                    current = current.Parent;
                }
            }

            return string.Empty;
        }

        private void LoadMatches()
        {
            allMatches.Clear();
            string csvPath = ResolveMatchesCsvPath();
            if (string.IsNullOrWhiteSpace(csvPath) || !File.Exists(csvPath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(csvPath);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] cols = lines[i].Split(',');
                if (cols.Length < 10)
                {
                    continue;
                }

                int id;
                if (!int.TryParse(cols[0].Trim(), out id))
                {
                    id = i;
                }

                decimal price;
                if (!decimal.TryParse(cols[9].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out price))
                {
                    price = 39.00m;
                }

                DateTime parsedDate;
                bool hasValidDate = DateTime.TryParseExact(
                    cols[7].Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate);

                allMatches.Add(new MatchItem
                {
                    Id = id,
                    Sport = cols[1].Trim(),
                    Symbol = cols[2].Trim(),
                    Title = cols[3].Trim(),
                    Teams = cols[4].Trim(),
                    Venue = cols[5].Trim(),
                    City = cols[6].Trim(),
                    DateText = cols[7].Trim(),
                    ParsedDate = parsedDate,
                    HasValidDate = hasValidDate,
                    TimeText = cols[8].Trim(),
                    Price = price
                });
            }
        }

        private void PopulateLocationFilter()
        {
            cmbLocation.Items.Clear();
            cmbLocation.Items.Add("All Locations");

            List<string> uniqueLocations = new List<string>();
            for (int i = 0; i < allMatches.Count; i++)
            {
                string loc = $"{allMatches[i].Venue} ({allMatches[i].City})";
                if (!uniqueLocations.Contains(loc))
                {
                    uniqueLocations.Add(loc);
                }
            }

            uniqueLocations.Sort(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < uniqueLocations.Count; i++)
            {
                cmbLocation.Items.Add(uniqueLocations[i]);
            }

            cmbLocation.SelectedIndex = 0;
        }

        private void ApplySearchAndFilters()
        {
            string keyword = txtKeyword.Text.Trim().ToLowerInvariant();
            string selectedLocation = cmbLocation.SelectedItem != null ? cmbLocation.SelectedItem.ToString() : "All Locations";
            bool filterByDate = chkUseDateRange.Checked;
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            if (filterByDate && toDate < fromDate)
            {
                DateTime swap = fromDate;
                fromDate = toDate;
                toDate = swap;
            }

            List<MatchItem> filtered = new List<MatchItem>();
            for (int i = 0; i < allMatches.Count; i++)
            {
                MatchItem m = allMatches[i];

                if (!string.Equals(selectedLocation, "All Locations", StringComparison.OrdinalIgnoreCase))
                {
                    string itemLoc = $"{m.Venue} ({m.City})";
                    if (!string.Equals(itemLoc, selectedLocation, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                if (filterByDate && m.HasValidDate)
                {
                    if (m.ParsedDate.Date < fromDate || m.ParsedDate.Date > toDate)
                    {
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(keyword))
                {
                    bool matchesText =
                        m.Teams.ToLowerInvariant().Contains(keyword) ||
                        m.Title.ToLowerInvariant().Contains(keyword) ||
                        m.Venue.ToLowerInvariant().Contains(keyword) ||
                        m.City.ToLowerInvariant().Contains(keyword) ||
                        m.Sport.ToLowerInvariant().Contains(keyword);

                    if (!matchesText)
                    {
                        continue;
                    }
                }

                filtered.Add(m);
            }

            lblResultsCount.Text = $"Showing {filtered.Count} of {allMatches.Count} NZ Matches";

            flowMatchResults.SuspendLayout();
            flowMatchResults.Controls.Clear();

            if (filtered.Count == 0)
            {
                flowMatchResults.Visible = false;
                panelNoResults.Visible = true;
                lblNoResultsTitle.Text = string.IsNullOrEmpty(keyword)
                    ? "No matches found for the selected venue or date range."
                    : $"No matches found matching \"{txtKeyword.Text.Trim()}\".";
            }
            else
            {
                panelNoResults.Visible = false;
                flowMatchResults.Visible = true;

                for (int i = 0; i < filtered.Count; i++)
                {
                    flowMatchResults.Controls.Add(CreateResultCard(filtered[i]));
                }
            }

            flowMatchResults.ResumeLayout(true);
        }

        private Panel CreateResultCard(MatchItem match)
        {
            Panel card = new Panel
            {
                Size = new Size(390, 148),
                Margin = new Padding(0, 0, 14, 14),
                BackColor = colorNavyCard
            };
            card.Paint += DrawBorder;

            Label lblSportDate = new Label
            {
                Location = new Point(14, 12),
                Size = new Size(360, 22),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = colorGold,
                Text = $"{match.Symbol} {match.Sport.ToUpperInvariant()}  •  {match.DateText}  {match.TimeText}"
            };

            Label lblTitle = new Label
            {
                Location = new Point(14, 36),
                Size = new Size(360, 24),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = match.Title
            };

            Label lblTeams = new Label
            {
                Location = new Point(14, 62),
                Size = new Size(360, 22),
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(203, 213, 225),
                Text = match.Teams
            };

            Label lblVenue = new Label
            {
                Location = new Point(14, 86),
                Size = new Size(360, 22),
                Font = new Font("Segoe UI", 9F),
                ForeColor = colorTextMuted,
                Text = $"{match.Venue}, {match.City}"
            };

            Label lblPrice = new Label
            {
                Location = new Point(14, 114),
                Size = new Size(200, 24),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 222, 128),
                Text = $"From ${match.Price:0.00} NZD"
            };

            Label lblBadge = new Label
            {
                Location = new Point(250, 114),
                Size = new Size(124, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = colorNavyElevated,
                ForeColor = colorOrange,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = "UPCOMING"
            };

            card.Controls.AddRange(new Control[] { lblSportDate, lblTitle, lblTeams, lblVenue, lblPrice, lblBadge });
            return card;
        }

        private void DrawBorder(object sender, PaintEventArgs e)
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

        private sealed class MatchItem
        {
            public int Id { get; set; }
            public string Sport { get; set; }
            public string Symbol { get; set; }
            public string Title { get; set; }
            public string Teams { get; set; }
            public string Venue { get; set; }
            public string City { get; set; }
            public string DateText { get; set; }
            public DateTime ParsedDate { get; set; }
            public bool HasValidDate { get; set; }
            public string TimeText { get; set; }
            public decimal Price { get; set; }
        }
    }
}