using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using KeePass.Plugins;
using KeePass.Util;
using KeePassLib;

namespace RightClickMenuTypePassword
{
    public sealed class RightClickMenuTypePasswordExt : Plugin
    {
        private IPluginHost pluginHost = null;

        public override bool Initialize(IPluginHost host)
        {
            if (host == null) return false;
            pluginHost = host;
            return true;
        }
        public override ToolStripMenuItem GetMenuItem(PluginMenuType t)
        {
            // Provide a menu item for the main location(s)
            if (t == PluginMenuType.Entry)
            {
                ToolStripMenuItem tsmi = new ToolStripMenuItem
                {
                    Text = "Type Password",
                    Image = EntryIcon
                };
                tsmi.Click += OnEntryTypePassword;
                return tsmi;
            }

            return null; // No menu items in other locations
        }

        private static readonly Image EntryIcon = LoadEntryIcon();

        private static Image LoadEntryIcon()
        {
            const string resourceName = "RightClickMenuTypePassword.Resources.icon.png";
            Assembly assembly = typeof(RightClickMenuTypePasswordExt).Assembly;
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new InvalidOperationException("The embedded menu icon resource is missing.");

                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
        }

        /*private void OnOptionsClicked(object sender, EventArgs e)
        {
            var item = (ToolStripMenuItem)sender;
            var parent = item.OwnerItem;
        }*/
        private void OnEntryTypeName(object sender, EventArgs e)
        {
            if (pluginHost.MainWindow.GetSelectedEntriesCount() == 1)
            {
                PwEntry pe = pluginHost.MainWindow.GetSelectedEntry(false);
                AutoType.PerformIntoPreviousWindow(Form.ActiveForm, pe, pluginHost.Database, "{USERNAME}");
            }
        }
        private void OnEntryTypePassword(object sender, EventArgs e)
        {
            if (pluginHost.MainWindow.GetSelectedEntriesCount() == 1)
            {
                PwEntry pe = pluginHost.MainWindow.GetSelectedEntry(false);
                AutoType.PerformIntoPreviousWindow(Form.ActiveForm, pe, pluginHost.Database, "{PASSWORD}");
            }
        }
    }
}