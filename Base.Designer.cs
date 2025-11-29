namespace Realmlist_Selector
{
	partial class Base
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Base));
			path = new TextBox();
			locate = new Button();
			realms = new ListBox();
			set = new Button();
			start = new Button();
			SuspendLayout();
			// 
			// path
			// 
			path.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			path.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
			path.Location = new Point(9, 11);
			path.Name = "path";
			path.ReadOnly = true;
			path.Size = new Size(653, 43);
			path.TabIndex = 0;
			// 
			// locate
			// 
			locate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			locate.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
			locate.Location = new Point(668, 12);
			locate.Name = "locate";
			locate.Size = new Size(120, 43);
			locate.TabIndex = 1;
			locate.Text = "Locate";
			locate.UseVisualStyleBackColor = true;
			locate.Click += locate_Click;
			// 
			// realms
			// 
			realms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			realms.Enabled = false;
			realms.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
			realms.FormattingEnabled = true;
			realms.ItemHeight = 37;
			realms.Location = new Point(12, 60);
			realms.Name = "realms";
			realms.Size = new Size(776, 337);
			realms.TabIndex = 2;
			realms.SelectedIndexChanged += realms_SelectedIndexChanged;
			// 
			// set
			// 
			set.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			set.Enabled = false;
			set.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
			set.Location = new Point(12, 403);
			set.Name = "set";
			set.Size = new Size(388, 43);
			set.TabIndex = 3;
			set.Text = "Set Realm";
			set.UseVisualStyleBackColor = true;
			set.Click += set_Click;
			// 
			// start
			// 
			start.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			start.Enabled = false;
			start.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
			start.Location = new Point(400, 403);
			start.Name = "start";
			start.Size = new Size(388, 43);
			start.TabIndex = 4;
			start.Text = "Start Game";
			start.UseVisualStyleBackColor = true;
			start.Click += start_Click;
			// 
			// Base
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(start);
			Controls.Add(set);
			Controls.Add(realms);
			Controls.Add(locate);
			Controls.Add(path);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "Base";
			Text = "Realm Selector";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox path;
		private Button locate;
		private ListBox realms;
		private Button set;
		private Button start;
	}
}