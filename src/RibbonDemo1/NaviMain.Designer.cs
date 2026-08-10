using System.ComponentModel;
using Majorsilence.Forms;

namespace RibbonDemo
{
	partial class NaviMain
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private IContainer components = null;

		/// <summary> 
		/// Clean up any resources being used.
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

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            Majorsilence.Forms.ComponentResourceManager resources = new Majorsilence.Forms.ComponentResourceManager(typeof(NaviMain));
            this.tlsNaviHelper = new Majorsilence.Forms.ToolStrip();
            this.tsbtnPin = new Majorsilence.Forms.ToolStripButton();
            this.tlstrpNaviButtons = new Majorsilence.Forms.ToolStrip();
            this.btnInbox = new Majorsilence.Forms.ToolStripButton();
            this.btnSearch = new Majorsilence.Forms.ToolStripButton();
            this.treeView1 = new Majorsilence.Forms.TreeView();
            this.lstViewImageList = new Majorsilence.Forms.ImageList(this.components);
            this.tlsNaviHelper.SuspendLayout();
            this.tlstrpNaviButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlsNaviHelper
            // 
            this.tlsNaviHelper.AutoSize = false;
            this.tlsNaviHelper.GripStyle = Majorsilence.Forms.ToolStripGripStyle.Hidden;
            this.tlsNaviHelper.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.tlsNaviHelper.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] {
            this.tsbtnPin});
            this.tlsNaviHelper.Location = new System.Drawing.Point(0, 0);
            this.tlsNaviHelper.Name = "tlsNaviHelper";
            this.tlsNaviHelper.RenderMode = Majorsilence.Forms.ToolStripRenderMode.Professional;
            this.tlsNaviHelper.RightToLeft = Majorsilence.Forms.RightToLeft.Yes;
            this.tlsNaviHelper.Size = new System.Drawing.Size(404, 24);
            this.tlsNaviHelper.TabIndex = 3;
            this.tlsNaviHelper.Text = "ToolStrip1";
            // 
            // tsbtnPin
            // 
            this.tsbtnPin.DisplayStyle = Majorsilence.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnPin.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("tsbtnPin.Image")));
            this.tsbtnPin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnPin.Name = "tsbtnPin";
            this.tsbtnPin.Size = new System.Drawing.Size(28, 21);
            this.tsbtnPin.Text = "ToolStripButton1";
            this.tsbtnPin.ToolTipText = "Hide Navigation Panel";
            // 
            // tlstrpNaviButtons
            // 
            this.tlstrpNaviButtons.AutoSize = false;
            this.tlstrpNaviButtons.Dock = Majorsilence.Forms.DockStyle.Bottom;
            this.tlstrpNaviButtons.Font = new Majorsilence.Forms.Drawing.Font("Tahoma", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold);
            this.tlstrpNaviButtons.GripStyle = Majorsilence.Forms.ToolStripGripStyle.Hidden;
            this.tlstrpNaviButtons.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] {
            this.btnInbox,
            this.btnSearch});
            this.tlstrpNaviButtons.LayoutStyle = Majorsilence.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.tlstrpNaviButtons.Location = new System.Drawing.Point(0, 713);
            this.tlstrpNaviButtons.MinimumSize = new System.Drawing.Size(250, 30);
            this.tlstrpNaviButtons.Name = "tlstrpNaviButtons";
            this.tlstrpNaviButtons.Padding = new Majorsilence.Forms.Padding(0, 2, 0, 0);
            this.tlstrpNaviButtons.RenderMode = Majorsilence.Forms.ToolStripRenderMode.Professional;
            this.tlstrpNaviButtons.Size = new System.Drawing.Size(404, 104);
            this.tlstrpNaviButtons.Stretch = true;
            this.tlstrpNaviButtons.TabIndex = 4;
            // 
            // btnInbox
            // 
            this.btnInbox.BackgroundImageLayout = Majorsilence.Forms.ImageLayout.Stretch;
            this.btnInbox.Checked = true;
            this.btnInbox.CheckOnClick = true;
            this.btnInbox.CheckState = Majorsilence.Forms.CheckState.Checked;
            this.btnInbox.Font = new Majorsilence.Forms.Drawing.Font("Tahoma", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold);
            this.btnInbox.Image = global::RibbonDemo.Properties.Resources.send32;
            this.btnInbox.ImageAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            this.btnInbox.ImageScaling = Majorsilence.Forms.ToolStripItemImageScaling.None;
            this.btnInbox.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnInbox.Margin = new Majorsilence.Forms.Padding(0);
            this.btnInbox.Name = "btnInbox";
            this.btnInbox.Padding = new Majorsilence.Forms.Padding(3);
            this.btnInbox.Size = new System.Drawing.Size(403, 42);
            this.btnInbox.Tag = "Inbox";
            this.btnInbox.Text = "Inbox";
            this.btnInbox.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = Majorsilence.Forms.SystemColors.Control;
            this.btnSearch.BackgroundImageLayout = Majorsilence.Forms.ImageLayout.Stretch;
            this.btnSearch.CheckOnClick = true;
            this.btnSearch.Font = new Majorsilence.Forms.Drawing.Font("Tahoma", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold);
            this.btnSearch.Image = global::RibbonDemo.Properties.Resources.find32;
            this.btnSearch.ImageAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            this.btnSearch.ImageScaling = Majorsilence.Forms.ToolStripItemImageScaling.None;
            this.btnSearch.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.btnSearch.Margin = new Majorsilence.Forms.Padding(0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Padding = new Majorsilence.Forms.Padding(3);
            this.btnSearch.Size = new System.Drawing.Size(403, 42);
            this.btnSearch.Tag = "Search";
            this.btnSearch.Text = "Search";
            this.btnSearch.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // treeView1
            // 
            this.treeView1.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.treeView1.ImageIndex = 0;
            this.treeView1.ImageList = this.lstViewImageList;
            this.treeView1.Location = new System.Drawing.Point(0, 24);
            this.treeView1.Name = "treeView1";
            this.treeView1.SelectedImageIndex = 0;
            this.treeView1.Size = new System.Drawing.Size(404, 689);
            this.treeView1.TabIndex = 5;
            // 
            // lstViewImageList
            // 
            this.lstViewImageList.ImageStream = ((Majorsilence.Forms.ImageListStreamer)(resources.GetObject("lstViewImageList.ImageStream")));
            this.lstViewImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.lstViewImageList.Images.SetKeyName(0, "folder-open.ico");
            this.lstViewImageList.Images.SetKeyName(1, "folder-open-4.ico");
            this.lstViewImageList.Images.SetKeyName(2, "File.ico");
            // 
            // NaviMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.tlsNaviHelper);
            this.Controls.Add(this.tlstrpNaviButtons);
            this.Name = "NaviMain";
            this.Size = new System.Drawing.Size(404, 817);
            this.tlsNaviHelper.ResumeLayout(false);
            this.tlsNaviHelper.PerformLayout();
            this.tlstrpNaviButtons.ResumeLayout(false);
            this.tlstrpNaviButtons.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        internal ToolStrip tlsNaviHelper;
        internal ToolStripButton tsbtnPin;
        internal ToolStrip tlstrpNaviButtons;
        internal ToolStripButton btnInbox;
        internal ToolStripButton btnSearch;
        private TreeView treeView1;
        internal ImageList lstViewImageList;
	}
}
