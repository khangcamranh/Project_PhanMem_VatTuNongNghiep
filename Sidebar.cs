using System;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace YourNamespace.Controls
{
    public class Sidebar : UserControl
    {
        private Panel pnlTop;
        private PictureBox picLogo;
        private Panel pnlMenu;
        private Panel pnlIndicator;
        private IconButton btnDashboard, btnRecruit, btnHR, btnNotifications, btnSettings;
        private Panel pnlBottom;
        private PictureBox picProfile;
        private Label lblName, lblRole;

        // Color palette (change to fit your branding)
        private readonly Color SidebarBack = Color.White;
        private readonly Color Accent = Color.FromArgb(44, 52, 114);      // deep indigo
        private readonly Color Muted = Color.FromArgb(95, 101, 136);      // muted indigo/gray
        private readonly Color Hover = Color.FromArgb(242, 244, 250);     // soft hover
        private readonly Color MainBg = Color.FromArgb(241, 244, 250);    // page background

        private IconButton currentButton;

        public Sidebar()
        {
            DoubleBuffered = true;
            Width = 240;
            BackColor = SidebarBack;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Top logo area
            pnlTop = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = SidebarBack };
            picLogo = new PictureBox { Size = new Size(72, 72), Location = new Point((Width - 72) / 2, 20), SizeMode = PictureBoxSizeMode.Zoom };
            // You can set picLogo.Image = Properties.Resources.yourLogo;
            pnlTop.Controls.Add(picLogo);
            Controls.Add(pnlTop);

            // Menu panel
            pnlMenu = new Panel { Dock = DockStyle.Fill, BackColor = SidebarBack, AutoScroll = true };
            pnlIndicator = new Panel { Size = new Size(6, 56), BackColor = Accent, Visible = false };
            pnlMenu.Controls.Add(pnlIndicator);

            // Buttons (stacked)
            btnDashboard = CreateIconButton("Dashboard", IconChar.ThLarge);
            btnRecruit = CreateIconButton("Rekrutmen", IconChar.ChartLine);
            btnHR = CreateIconButton("Kepegawaian", IconChar.Users);
            btnNotifications = CreateIconButton("Notifikasi", IconChar.Bell);
            btnSettings = CreateIconButton("Pengaturan", IconChar.Cog);

            pnlMenu.Controls.AddRange(new Control[] { btnSettings, btnNotifications, btnHR, btnRecruit, btnDashboard });
            // Add them in reverse order so Dock.Top stacks correctly
            btnDashboard.Dock = DockStyle.Top;
            btnRecruit.Dock = DockStyle.Top;
            btnHR.Dock = DockStyle.Top;
            btnNotifications.Dock = DockStyle.Top;
            btnSettings.Dock = DockStyle.Top;

            Controls.Add(pnlMenu);

            // Bottom profile area
            pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 120, BackColor = SidebarBack, Padding = new Padding(12) };
            picProfile = new PictureBox { Size = new Size(48, 48), Location = new Point(12, 12), SizeMode = PictureBoxSizeMode.Zoom };
            // picProfile.Image = Properties.Resources.profile; // set image resource
            lblName = new Label { Text = "Nama", Font = new Font("Segoe UI", 9F, FontStyle.Regular), ForeColor = Muted, Location = new Point(72, 10), AutoSize = true };
            lblRole = new Label { Text = "Jabatan", Font = new Font("Segoe UI", 8F, FontStyle.Regular), ForeColor = Color.FromArgb(170, 170, 185), Location = new Point(72, 34), AutoSize = true };

            pnlBottom.Controls.Add(picProfile);
            pnlBottom.Controls.Add(lblName);
            pnlBottom.Controls.Add(lblRole);
            Controls.Add(pnlBottom);

            // Default select
            SelectButton(btnDashboard);
        }

        private IconButton CreateIconButton(string text, IconChar icon)
        {
            var b = new IconButton
            {
                Text = "  " + text,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                IconChar = icon,
                IconColor = Muted,
                IconFont = IconFont.Auto,
                IconSize = 20,
                Height = 56,
                FlatStyle = FlatStyle.Flat,
                BackColor = SidebarBack,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 10F),
                Padding = new Padding(18, 0, 0, 0),
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => { if (s != currentButton) b.BackColor = Hover; };
            b.MouseLeave += (s, e) => { if (s != currentButton) b.BackColor = SidebarBack; };
            b.Click += (s, e) => SelectButton(b);
            return b;
        }

        private void SelectButton(IconButton button)
        {
            if (currentButton != null)
            {
                currentButton.BackColor = SidebarBack;
                currentButton.ForeColor = Muted;
                currentButton.IconColor = Muted;
            }

            currentButton = button;
            currentButton.BackColor = Color.White;
            currentButton.ForeColor = Accent;
            currentButton.IconColor = Accent;

            pnlIndicator.Visible = true;
            pnlIndicator.Top = currentButton.Top;
            pnlIndicator.Height = currentButton.Height;
            pnlIndicator.BringToFront();

            // Raise an event or navigation here if needed
            // OnMenuClicked?.Invoke(this, new MenuEventArgs(currentButton.Text.Trim()));
        }

        // Optional: expose a method to update profile
        public void SetProfile(Image avatar, string name, string role)
        {
            picProfile.Image = avatar;
            lblName.Text = name;
            lblRole.Text = role;
        }
    }
}