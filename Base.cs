using System.Diagnostics;
using System.Runtime.InteropServices;
using TTMC.Realmlist;

namespace Realmlist_Selector
{
	public partial class Base : Form
	{
		private API api;
		private Dictionary<string, Realm> list;
		public Base()
		{
			api = new();
			list = api.GetRealms();
			InitializeComponent();
		}
		private void locate_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				path.Text = folderBrowserDialog.SelectedPath;
				realms.Enabled = true;
				start.Enabled = true;
				realms.Items.Clear();
				list = api.GetRealms();
				foreach (string value in list.Keys)
				{
					realms.Items.Add(value);
				}
			}
		}
		private void set_Click(object sender, EventArgs e)
		{
			string nzx = $"{path.Text}\\WTF\\Config.wtf";
			if (realms.SelectedIndex >= 0)
			{
				object? obj = realms.SelectedItem;
				if (obj != null && File.Exists(nzx))
				{
					string selected = (string)obj;
					List<string> lines = File.ReadAllLines(nzx).ToList();
					string? line = lines.Where(x => x.ToLower().StartsWith("set realmlist")).FirstOrDefault();
					if (!string.IsNullOrEmpty(line))
					{
						string? value = list[selected].realmlist;
						if (!string.IsNullOrEmpty(value))
						{
							lines.Remove(line);
							lines.Add($"SET realmlist \"{value}\"");
						}
					}
					line = lines.Where(x => x.ToLower().StartsWith("set portal")).FirstOrDefault();
					if (!string.IsNullOrEmpty(line))
					{
						string? value = list[selected].portal;
						if (!string.IsNullOrEmpty(value))
						{
							lines.Remove(line);
							lines.Add($"SET portal \"{value}\"");
						}
					}
					File.WriteAllLines(nzx, lines);
					MessageBox.Show($"Realmlist set successfully to {selected}");
				}
			}
		}
		private void realms_SelectedIndexChanged(object sender, EventArgs e)
		{
			set.Enabled = realms.SelectedIndex >= 0;
		}
		private void start_Click(object sender, EventArgs e)
		{
			if (RuntimeInformation.OSArchitecture == Architecture.X64 && File.Exists($"{path.Text}\\Wow-64.exe"))
			{
				Process.Start($"{path.Text}\\Wow-64.exe");
				return;
			}
			else if (RuntimeInformation.OSArchitecture == Architecture.X86 && File.Exists($"{path.Text}\\Wow.exe"))
			{
				Process.Start($"{path.Text}\\Wow-64.exe");
				return;
			}
			MessageBox.Show("Wow executable not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}