using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Region_Editor {
    public partial class ModifyRegion : Form {
        public bool Canceled = false;
        public Region ModdedRegion = new Region();

        public ModifyRegion() {
            InitializeComponent();
        }

        public void Initialize(Region region) {
            ModdedRegion = region;

            if (region.Name != null)
                regionName.Text = region.Name;

            if (region.Priority != 9999)
                priority.Text = region.Priority.ToString();

            if (region.Type != null)
                regionType.Text = region.Type;

            if (region.RuneName != null)
                runeName.Text = region.RuneName;

            if (region.MusicName != null)
                music.Text = region.MusicName;

            if (region.GoLocation.X != 9999) {
                goX.Text = region.GoLocation.X.ToString();
                goY.Text = region.GoLocation.Y.ToString();
                goZ.Text = region.GoLocationZ.ToString();
            }

            if (region.Entrance.X != 9999) {
                entranceX.Text = region.Entrance.X.ToString();
                entranceY.Text = region.Entrance.Y.ToString();
            }

            if (region.MinZRange != 9999)
                minZRange.Text = region.MinZRange.ToString();

            if (!region.LogoutDelayActive)
                disableLogoutDelay.Checked = true;

            if (region.GuardsDisabled)
                disableGuards.Checked = true;

            if (region.SmartNoHousing)
                smartNoHousing.Checked = true;

            if (region.QuestType != null)
                questType.Text = region.QuestType;

            if (region.QuestMin != null)
                questIncomplete.Text = region.QuestMin;

            if (region.QuestComplete != null)
                questComplete.Text = region.QuestComplete;

            if (region.QuestMessage != 0)
                questMessage.Text = region.QuestMessage.ToString();
        }

        private void setButton_Click(object sender, EventArgs e) {
            if (regionName.Text != "")
                ModdedRegion.Name = regionName.Text;
            else
                ModdedRegion.Name = null;

            if (priority.Text != "") {
                try { ModdedRegion.Priority = Convert.ToInt32(priority.Text); } catch { ModdedRegion.Priority = 9999; }
            } else
                ModdedRegion.Priority = 9999;

            if (regionType.Text != "")
                ModdedRegion.Type = regionType.Text;
            else
                ModdedRegion.Type = null;

            if (runeName.Text != "")
                ModdedRegion.RuneName = runeName.Text;
            else
                ModdedRegion.RuneName = null;

            if (music.Text != "")
                ModdedRegion.MusicName = music.Text;
            else
                ModdedRegion.MusicName = null;

            if (goX.Text != "" && goY.Text != "" && goZ.Text != "") {
                try {
                    ModdedRegion.GoLocation = new Point(Convert.ToInt32(goX.Text), Convert.ToInt32(goY.Text));
                    ModdedRegion.GoLocationZ = Convert.ToInt32(goZ.Text);
                } catch {
                    ModdedRegion.GoLocation = new Point(9999, 9999);
                    ModdedRegion.GoLocationZ = 9999;
                }
            } else {
                ModdedRegion.GoLocation = new Point(9999, 9999);
                ModdedRegion.GoLocationZ = 9999;
            }

            if (entranceX.Text != "" && entranceY.Text != "") {
                try {
                    ModdedRegion.Entrance = new Point(Convert.ToInt32(entranceX.Text), Convert.ToInt32(entranceY.Text));
                } catch {
                    ModdedRegion.Entrance = new Point(9999, 9999);
                }
            } else {
                ModdedRegion.Entrance = new Point(9999, 9999);
            }

            if (minZRange.Text != "") {
                try { ModdedRegion.MinZRange = Convert.ToInt32(minZRange.Text); } catch { ModdedRegion.MinZRange = 9999; }
            } else
                ModdedRegion.MinZRange = 9999;

            ModdedRegion.LogoutDelayActive = !disableLogoutDelay.Checked;
            ModdedRegion.GuardsDisabled = disableGuards.Checked;
            ModdedRegion.SmartNoHousing = smartNoHousing.Checked;

            if (questType.Text != "")
                ModdedRegion.QuestType = questType.Text;
            else
                ModdedRegion.QuestType = null;

            if (questIncomplete.Text != "")
                ModdedRegion.QuestMin = questIncomplete.Text;
            else
                ModdedRegion.QuestMin = null;

            if (questComplete.Text != "")
                ModdedRegion.QuestComplete = questComplete.Text;
            else
                ModdedRegion.QuestComplete = null;

            if (questMessage.Text != "") {
                try { ModdedRegion.QuestMessage = Convert.ToInt32(questMessage.Text); } catch { ModdedRegion.QuestMessage = 0; }
            } else
                ModdedRegion.QuestMessage = 0;

            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e) {
            Canceled = true;
            Close();
        }

        private string allowedString = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890_";

        private void regionType_TextChanged(object sender, EventArgs e) {
            List<char> invalid = new List<char>();

            // Determine if invalid characters are present
            foreach (char c in Text)
                if (allowedString.IndexOf(c) < 0 && !invalid.Contains(c))
                    invalid.Add(c);

            // Determine if invalid characters are present
            foreach (char c in Text)
                if (allowedString.IndexOf(c) < 0 && !invalid.Contains(c))
                    invalid.Add(c);

            StringBuilder sb = new StringBuilder(Text);

            // Filter out the invalid characters from the text
            foreach (char c in invalid)
                sb.Replace(c.ToString(), "");

            Text = sb.ToString();
        }

        private void regionType_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == 8) {
                e.Handled = false;
            } else {
                e.Handled = true;

                // If the key pressed is in the allowed list, then process the keypress
                foreach (char c in allowedString)
                    if (e.KeyChar == c)
                        e.Handled = false;
            }
        }

        internal void UpdateRegion(Region r, TreeNode node) {

            r.Type = ModdedRegion.Type;
            r.Priority = ModdedRegion.Priority;
            r.Name = ModdedRegion.Name;

            r.RuneName = ModdedRegion.RuneName;
            r.GoLocation = ModdedRegion.GoLocation;
            r.GoLocationZ = ModdedRegion.GoLocationZ;
            r.Entrance = ModdedRegion.Entrance;
            r.MusicName = ModdedRegion.MusicName;
            r.MinZRange = ModdedRegion.MinZRange;
            r.LogoutDelayActive = ModdedRegion.LogoutDelayActive;
            r.GuardsDisabled = ModdedRegion.GuardsDisabled;
            r.SmartNoHousing = ModdedRegion.SmartNoHousing;
            r.QuestType = ModdedRegion.QuestType;
            r.QuestMin = ModdedRegion.QuestMin;
            r.QuestComplete = ModdedRegion.QuestComplete;
            r.QuestMessage = ModdedRegion.QuestMessage;

            node.Text = String.Format("{0}{1}{2}", r.Name, (r.Priority != 9999 ? String.Format(", Priority : {0}", r.Priority) : ""),
           (r.Type != null ? String.Format(", [{0}]", r.Type) : ""));


            if (r.RuneName != null) AddNode(node,String.Format("Rune Name = \"{0}\"", r.RuneName), RETag.eTagType.RUNENAME);
            else RemoveNode(node,RETag.eTagType.RUNENAME);

            if (r.GoLocation.X != 9999) AddNode(node, String.Format("Go Location : ({0}, {1}, {2})", r.GoLocation.X, r.GoLocation.Y, r.GoLocationZ), RETag.eTagType.GOLOCATION);
            else RemoveNode(node, RETag.eTagType.GOLOCATION);

            if (r.Entrance.X != 9999) AddNode(node, String.Format("Entrance : ({0}, {1})", r.Entrance.X, r.Entrance.Y), RETag.eTagType.ENTRANCE);
            else RemoveNode(node, RETag.eTagType.ENTRANCE);

            if (r.MusicName != null) AddNode(node, String.Format("Music : {0}", r.MusicName), RETag.eTagType.MUSIC);
            else RemoveNode(node, RETag.eTagType.MUSIC);

            if (r.MinZRange != 9999) AddNode(node, String.Format("Minimum Z Range : {0}", r.MinZRange), RETag.eTagType.MINZRANGE);
            else RemoveNode(node, RETag.eTagType.MINZRANGE);

            if (!r.LogoutDelayActive) AddNode(node, String.Format("Logout Delay Not Active"), RETag.eTagType.LOGOUTDELAY);
            else RemoveNode(node, RETag.eTagType.LOGOUTDELAY);

            if (r.GuardsDisabled) AddNode(node, String.Format("Guards Disabled"), RETag.eTagType.GUARDS);
            else RemoveNode(node, RETag.eTagType.GUARDS);

            if (r.SmartNoHousing) AddNode(node, String.Format("Smart NoHousing Active"), RETag.eTagType.SMARTHOUSING);
            else RemoveNode(node, RETag.eTagType.SMARTHOUSING);

            if (r.Type == "QuestOfferRegion" || r.Type == "CancelQuestRegion") AddNode(node, String.Format("Quest Type : \"{0}\"", r.QuestType), RETag.eTagType.QUESTTYPE);
            else RemoveNode(node, RETag.eTagType.QUESTTYPE);

            if (r.Type == "QuestNoEntryRegion" ) AddNode(node, String.Format("Quest Type : \"{0}\", Objective = \"{1}\", Message = {2}", r.QuestType, r.QuestMin, r.QuestMessage), RETag.eTagType.QUESTNOENTRY);
            else RemoveNode(node, RETag.eTagType.QUESTNOENTRY);

            if (r.Type == "QuestCompleteObjectiveRegion") AddNode(node, String.Format("Quest Type : \"{0}\", Objective = \"{1}\"", r.QuestType, r.QuestComplete), RETag.eTagType.QUESTCOMPLETE);
            else RemoveNode(node, RETag.eTagType.QUESTCOMPLETE);

        }

        private void RemoveNode(TreeNode node, RETag.eTagType rUNENAME) {
           foreach (TreeNode n in node.Nodes) {
                if (((RETag)n.Tag).type == rUNENAME) { node.Nodes.Remove(n); break; }
           }
        }

        private void AddNode(TreeNode node, string v, RETag.eTagType rUNENAME) {
            foreach (TreeNode n in node.Nodes) {
                if (((RETag)n.Tag).type == rUNENAME) { n.Text=v; return; }
            }
            TreeNode cn = new TreeNode(v);
            RETag tag = node.Tag as RETag;
            cn.Tag = new RETag(rUNENAME,tag.region);
            node.Nodes.Add(cn);
        }
    }
}
