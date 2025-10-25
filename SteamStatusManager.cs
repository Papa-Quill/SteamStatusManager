using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace SteamStatusManager
{
    public partial class SteamStatusManager : Form
    {
        private readonly string steamPath = @"C:\Program Files (x86)\Steam";
        private const int MaxProfilesPerRow = 5;
        private const int AvatarSize = 128;
        private const int NewPadding = 10;
        private const int LabelHeight = 20;

        public SteamStatusManager()
        {
            InitializeComponent();
            LoadProfiles();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadProfiles()
        {
            string userDataPath = Path.Combine(steamPath, "userdata");
            if (!Directory.Exists(userDataPath))
            {
                MessageBox.Show("Steam userdata directory not found!");
                return;
            }

            var profileFolders = Directory.GetDirectories(userDataPath);
            int x = NewPadding, y = 40, count = 0;

            foreach (var folder in profileFolders)
            {
                string localConfigPath = Path.Combine(folder, "config", "localconfig.vdf");
                if (!File.Exists(localConfigPath)) continue;

                try
                {
                    string fileText = File.ReadAllText(localConfigPath);

                    // --- Find persona name ---
                    var nameMatch = Regex.Match(fileText, "\"PersonaName\"\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
                    string personaName = nameMatch.Success ? nameMatch.Groups[1].Value : "Unknown";

                    // --- Find SteamID ---
                    // "GetEquippedProfileItemsForUser###########"
                    var idMatch = Regex.Match(fileText, "GetEquippedProfileItemsForUser(\\d+)", RegexOptions.IgnoreCase);
                    if (!idMatch.Success)
                    {
                        // Some profiles might still have friendstore_playercache, fallback
                        var friendMatch = Regex.Match(fileText, "\"steamid\"\\s*\"(\\d+)\"", RegexOptions.IgnoreCase);
                        if (!friendMatch.Success)
                        {
                            // skip if we can't find any ID
                            continue;
                        }
                        else
                        {
                            idMatch = friendMatch;
                        }
                    }

                    string steamID = idMatch.Groups[1].Value;

                    // --- Avatar path ---
                    string avatarPath = Path.Combine(steamPath, "config", "avatarcache", $"{steamID}.png");
                    Image avatar = File.Exists(avatarPath)
                        ? Image.FromFile(avatarPath)
                        : SystemIcons.Question.ToBitmap();

                    // --- PictureBox ---
                    PictureBox pb = new()
                    {
                        Image = avatar,
                        Size = new Size(AvatarSize, AvatarSize),
                        Location = new Point(x, y),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Cursor = Cursors.Hand,
                        Tag = new ProfileData { SteamID = steamID, Folder = folder }
                    };
                    pb.Click += Profile_Click;

                    // --- Label ---
                    Label lbl = new()
                    {
                        Text = personaName,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Size = new Size(AvatarSize, LabelHeight),
                        Location = new Point(x, y + AvatarSize + 5),
                        Cursor = Cursors.Hand,
                        Tag = pb.Tag
                    };
                    lbl.Click += Profile_Click;

                    this.Controls.Add(pb);
                    this.Controls.Add(lbl);

                    count++;
                    if (count % MaxProfilesPerRow == 0)
                    {
                        x = NewPadding;
                        y += AvatarSize + LabelHeight + 30;
                    }
                    else
                    {
                        x += AvatarSize + NewPadding;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading {folder}: {ex.Message}");
                }
            }

            // --- Auto resize form ---
            int rows = (int)Math.Ceiling((double)count / MaxProfilesPerRow);
            this.AutoScroll = true;
            this.ClientSize = new Size(
                (AvatarSize + NewPadding) * Math.Min(count, MaxProfilesPerRow) + NewPadding,
                rows * (AvatarSize + LabelHeight + 30) + 10
            );
            BtnClose.Location = new Point(this.ClientSize.Width - BtnClose.Width - 10, 10);
        }


        private void Profile_Click(object? sender, EventArgs e)
        {
            if (sender is not Control ctrl || ctrl.Tag is not ProfileData data) return;

            ContextMenuStrip menu = new();

            // --- Status options ---
            menu.Items.Add("Offline", null, (_, _) => SetPersonaState(data, 0));
            menu.Items.Add("Online", null, (_, _) => SetPersonaState(data, 1));
            menu.Items.Add("Away", null, (_, _) => SetPersonaState(data, 3));
            menu.Items.Add("Invisible", null, (_, _) => SetPersonaState(data, 7));

            // --- Separator ---
            menu.Items.Add(new ToolStripSeparator());

            // --- Open Config Folder ---
            menu.Items.Add("Open Config Folder", null, (_, _) =>
            {
                try
                {
                    string configPath = Path.Combine(data.Folder, "config");
                    if (Directory.Exists(configPath))
                        Process.Start("explorer.exe", configPath);
                    else
                        MessageBox.Show("Config folder not found.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening config folder: {ex.Message}");
                }
            });

            // --- Open Avatar Folder ---
            menu.Items.Add("Open Avatar Folder", null, (_, _) =>
            {
                try
                {
                    string avatarPath = Path.Combine(steamPath, "config", "avatarcache");
                    if (Directory.Exists(avatarPath))
                        Process.Start("explorer.exe", avatarPath);
                    else
                        MessageBox.Show("Avatar folder not found.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening avatar folder: {ex.Message}");
                }
            });

            menu.Show(ctrl, new Point(0, ctrl.Height));
        }

        private void SetPersonaState(ProfileData profile, int state)
        {
            if (IsSteamRunning())
            {
                MessageBox.Show("Please close Steam before changing status.\n\nSteam overwrites this file while running.",
                    "Steam Running", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string localConfigPath = Path.Combine(profile.Folder, "config", "localconfig.vdf");
            if (!File.Exists(localConfigPath))
            {
                MessageBox.Show("Local config not found for this profile!");
                return;
            }

            string text = File.ReadAllText(localConfigPath);
            string localId = Path.GetFileName(profile.Folder);

            // Match the ePersonaState number only
            string pattern = "\"FriendStoreLocalPrefs_" + Regex.Escape(localId) + "\"\\s*\"\\{\\\\\"ePersonaState\\\\\":(\\d+)(,)";
            var regex = new Regex(pattern, RegexOptions.Singleline);

            text = regex.Replace(text, match =>
            {
                // Group 1 = the old state number
                // Group 2 = the comma after the number
                string before = match.Value.Substring(0, match.Groups[1].Index - match.Index);
                string after = match.Value.Substring(match.Groups[1].Index - match.Index + match.Groups[1].Length);
                return before + state.ToString() + after;
            });

            File.WriteAllText(localConfigPath, text);
            MessageBox.Show($"Set {profile.SteamID} status to {state}");
        }

        private bool IsSteamRunning()
        {
            try
            {
                return Process.GetProcessesByName("steam").Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private static void GrabWindow(IntPtr handle)
        {
            ReleaseCapture();
            SendMessage(handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }

        private void SteamStatusManager_MouseDown(object sender, MouseEventArgs e)
        { if (e.Button == MouseButtons.Left) GrabWindow(Handle); }

        private record SteamProfile
        {
            public string Steamid { get; set; } = "";
            public string Persona_name { get; set; } = "";
        }

        private record ProfileData
        {
            public string SteamID { get; set; } = "";
            public string Folder { get; set; } = "";
        }
    }
}
