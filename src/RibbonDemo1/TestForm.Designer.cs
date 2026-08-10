using System.ComponentModel;
using Majorsilence.Forms.Ribbons;
using Ribbon = Majorsilence.Forms.Ribbons.Ribbon;
using Majorsilence.Forms;

namespace RibbonDemo
{
    partial class TestForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Majorsilence.Forms.ComponentResourceManager resources = new Majorsilence.Forms.ComponentResourceManager(typeof(TestForm));
            this.button1 = new Majorsilence.Forms.Button();
            this.button2 = new Majorsilence.Forms.Button();
            this.button3 = new Majorsilence.Forms.Button();
            this.ribbon1 = new Majorsilence.Forms.Ribbons.Ribbon();
            this.ribbonOrbMenuItem1 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonButton3 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonTab1 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel2 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonUpDown1 = new Majorsilence.Forms.Ribbons.RibbonUpDown();
            this.ribbonSeparator1 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonPanel3 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonCheckBox1 = new Majorsilence.Forms.Ribbons.RibbonCheckBox();
            this.ribbonCheckBox2 = new Majorsilence.Forms.Ribbons.RibbonCheckBox();
            this.ribbonCheckBox3 = new Majorsilence.Forms.Ribbons.RibbonCheckBox();
            this.ribbonCheckBox4 = new Majorsilence.Forms.Ribbons.RibbonCheckBox();
            this.ribbonSeparator2 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonPanel1 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonComboBox1 = new Majorsilence.Forms.Ribbons.RibbonComboBox();
            this.ribbonButton1 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton2 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonComboBox2 = new Majorsilence.Forms.Ribbons.RibbonComboBox();
            this.ribbonTextBox1 = new Majorsilence.Forms.Ribbons.RibbonTextBox();
            this.ribbonButton4 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel4 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton5 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel5 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton6 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonTab2 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(89, 218);
            this.button1.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(313, 192);
            this.button2.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(161, 28);
            this.button2.TabIndex = 2;
            this.button2.Text = "Start Flashing";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(313, 228);
            this.button3.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(161, 28);
            this.button3.TabIndex = 3;
            this.button3.Text = "Stop Flashing";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // ribbon1
            // 
            this.ribbon1.Font = new Majorsilence.Forms.Drawing.Font("Segoe UI", 9F, Majorsilence.Forms.Drawing.FontStyle.Bold, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ribbon1.Location = new System.Drawing.Point(0, 0);
            this.ribbon1.Margin = new Majorsilence.Forms.Padding(4);
            this.ribbon1.Minimized = false;
            this.ribbon1.Name = "ribbon1";
            // 
            // 
            // 
            this.ribbon1.OrbDropDown.BorderRoundness = 8;
            this.ribbon1.OrbDropDown.Location = new System.Drawing.Point(0, 0);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem1);
            this.ribbon1.OrbDropDown.Name = "";
            this.ribbon1.OrbDropDown.Size = new System.Drawing.Size(527, 116);
            this.ribbon1.OrbDropDown.TabIndex = 0;
            this.ribbon1.OrbStyle = Majorsilence.Forms.Ribbons.RibbonOrbStyle.Office_2013;
            this.ribbon1.OrbText = "OrbText";
            // 
            // 
            // 
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonButton3);
            this.ribbon1.QuickAccessToolbar.Visible = false;
            this.ribbon1.RibbonTabFont = new Majorsilence.Forms.Drawing.Font("Trebuchet MS", 9F);
            this.ribbon1.Size = new System.Drawing.Size(1057, 150);
            this.ribbon1.TabIndex = 0;
            this.ribbon1.Tabs.Add(this.ribbonTab1);
            this.ribbon1.Tabs.Add(this.ribbonTab2);
            this.ribbon1.TabSpacing = 4;
            this.ribbon1.Text = "ribbon1";
            this.ribbon1.ThemeColor = Majorsilence.Forms.Ribbons.RibbonTheme.Blue;
            // 
            // ribbonOrbMenuItem1
            // 
            this.ribbonOrbMenuItem1.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.Image")));
            this.ribbonOrbMenuItem1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.LargeImage")));
            this.ribbonOrbMenuItem1.Name = "ribbonOrbMenuItem1";
            this.ribbonOrbMenuItem1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.SmallImage")));
            this.ribbonOrbMenuItem1.Text = "Menu 1";
            // 
            // ribbonButton3
            // 
            this.ribbonButton3.Image = global::RibbonDemo.Properties.Resources.copy16;
            this.ribbonButton3.LargeImage = global::RibbonDemo.Properties.Resources.copy16;
            this.ribbonButton3.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton3.Name = "ribbonButton3";
            this.ribbonButton3.SmallImage = global::RibbonDemo.Properties.Resources.copy16;
            // 
            // ribbonTab1
            // 
            this.ribbonTab1.Name = "ribbonTab1";
            this.ribbonTab1.Panels.Add(this.ribbonPanel2);
            this.ribbonTab1.Panels.Add(this.ribbonPanel3);
            this.ribbonTab1.Panels.Add(this.ribbonPanel1);
            this.ribbonTab1.Panels.Add(this.ribbonPanel4);
            this.ribbonTab1.Panels.Add(this.ribbonPanel5);
            this.ribbonTab1.Text = "ribbonTab1";
            // 
            // ribbonPanel2
            // 
            this.ribbonPanel2.Items.Add(this.ribbonUpDown1);
            this.ribbonPanel2.Items.Add(this.ribbonSeparator1);
            this.ribbonPanel2.Name = "ribbonPanel2";
            this.ribbonPanel2.Text = "Up Down Control";
            // 
            // ribbonUpDown1
            // 
            this.ribbonUpDown1.AllowTextEdit = false;
            this.ribbonUpDown1.Name = "ribbonUpDown1";
            this.ribbonUpDown1.Text = "Up/Down:";
            this.ribbonUpDown1.TextBoxText = "10";
            this.ribbonUpDown1.TextBoxWidth = 50;
            // 
            // ribbonSeparator1
            // 
            this.ribbonSeparator1.DrawBackground = false;
            this.ribbonSeparator1.Name = "ribbonSeparator1";
            this.ribbonSeparator1.Visible = false;
            // 
            // ribbonPanel3
            // 
            this.ribbonPanel3.Items.Add(this.ribbonCheckBox1);
            this.ribbonPanel3.Items.Add(this.ribbonCheckBox2);
            this.ribbonPanel3.Items.Add(this.ribbonCheckBox3);
            this.ribbonPanel3.Items.Add(this.ribbonCheckBox4);
            this.ribbonPanel3.Items.Add(this.ribbonSeparator2);
            this.ribbonPanel3.Name = "ribbonPanel3";
            this.ribbonPanel3.Text = "CheckBoxes";
            // 
            // ribbonCheckBox1
            // 
            this.ribbonCheckBox1.Checked = true;
            this.ribbonCheckBox1.Name = "ribbonCheckBox1";
            this.ribbonCheckBox1.Style = Majorsilence.Forms.Ribbons.RibbonCheckBox.CheckBoxStyle.RadioButton;
            this.ribbonCheckBox1.Text = "Left Justify";
            this.ribbonCheckBox1.CheckBoxCheckChanging += new System.ComponentModel.CancelEventHandler(this.ribbonCheckBox1_CheckBoxCheckChanging);
            // 
            // ribbonCheckBox2
            // 
            this.ribbonCheckBox2.CheckBoxOrientation = Majorsilence.Forms.Ribbons.RibbonCheckBox.CheckBoxOrientationEnum.Right;
            this.ribbonCheckBox2.Checked = true;
            this.ribbonCheckBox2.Name = "ribbonCheckBox2";
            this.ribbonCheckBox2.Text = "Right Justify";
            // 
            // ribbonCheckBox3
            // 
            this.ribbonCheckBox3.Name = "ribbonCheckBox3";
            this.ribbonCheckBox3.Style = Majorsilence.Forms.Ribbons.RibbonCheckBox.CheckBoxStyle.RadioButton;
            this.ribbonCheckBox3.Text = "radio 2";
            // 
            // ribbonCheckBox4
            // 
            this.ribbonCheckBox4.Name = "ribbonCheckBox4";
            this.ribbonCheckBox4.Text = "checkbox 2";
            // 
            // ribbonSeparator2
            // 
            this.ribbonSeparator2.Name = "ribbonSeparator2";
            // 
            // ribbonPanel1
            // 
            this.ribbonPanel1.Items.Add(this.ribbonComboBox1);
            this.ribbonPanel1.Items.Add(this.ribbonComboBox2);
            this.ribbonPanel1.Items.Add(this.ribbonTextBox1);
            this.ribbonPanel1.Items.Add(this.ribbonButton4);
            this.ribbonPanel1.Name = "ribbonPanel1";
            this.ribbonPanel1.Text = "Label Width Property";
            // 
            // ribbonComboBox1
            // 
            this.ribbonComboBox1.DropDownItems.Add(this.ribbonButton1);
            this.ribbonComboBox1.DropDownItems.Add(this.ribbonButton2);
            this.ribbonComboBox1.LabelWidth = 90;
            this.ribbonComboBox1.Name = "ribbonComboBox1";
            this.ribbonComboBox1.SelectedIndex = -1;
            this.ribbonComboBox1.Text = "Right Justify:";
            this.ribbonComboBox1.TextBoxText = "AllowTextEdit";
            this.ribbonComboBox1.TextBoxWidth = 150;
            this.ribbonComboBox1.DropDownItemClicked += new Majorsilence.Forms.Ribbons.RibbonComboBox.RibbonItemEventHandler(this.ribbonComboBox1_DropDownItemClicked);
            // 
            // ribbonButton1
            // 
            this.ribbonButton1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.Image")));
            this.ribbonButton1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.LargeImage")));
            this.ribbonButton1.Name = "ribbonButton1";
            this.ribbonButton1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.SmallImage")));
            this.ribbonButton1.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDownListItem;
            this.ribbonButton1.Text = "First Item";
            // 
            // ribbonButton2
            // 
            this.ribbonButton2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.Image")));
            this.ribbonButton2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.LargeImage")));
            this.ribbonButton2.Name = "ribbonButton2";
            this.ribbonButton2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.SmallImage")));
            this.ribbonButton2.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDownListItem;
            this.ribbonButton2.Text = "Second Item";
            // 
            // ribbonComboBox2
            // 
            this.ribbonComboBox2.LabelWidth = 90;
            this.ribbonComboBox2.Name = "ribbonComboBox2";
            this.ribbonComboBox2.SelectedIndex = -1;
            this.ribbonComboBox2.Text = "Labels:";
            this.ribbonComboBox2.TextBoxText = null;
            // 
            // ribbonTextBox1
            // 
            this.ribbonTextBox1.Name = "ribbonTextBox1";
            this.ribbonTextBox1.Text = "Textbox";
            this.ribbonTextBox1.TextBoxText = null;
            // 
            // ribbonButton4
            // 
            this.ribbonButton4.CheckOnClick = true;
            this.ribbonButton4.Image = global::RibbonDemo.Properties.Resources.close32;
            this.ribbonButton4.LargeImage = global::RibbonDemo.Properties.Resources.close32;
            this.ribbonButton4.Name = "ribbonButton4";
            this.ribbonButton4.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton4.SmallImage")));
            // 
            // ribbonPanel4
            // 
            this.ribbonPanel4.Items.Add(this.ribbonButton5);
            this.ribbonPanel4.Name = "ribbonPanel4";
            this.ribbonPanel4.Text = "Alternating Image";
            // 
            // ribbonButton5
            // 
            this.ribbonButton5.FlashEnabled = true;
            this.ribbonButton5.FlashImage = global::RibbonDemo.Properties.Resources.close32;
            this.ribbonButton5.FlashSmallImage = global::RibbonDemo.Properties.Resources.casing16;
            this.ribbonButton5.Image = global::RibbonDemo.Properties.Resources.addons32;
            this.ribbonButton5.LargeImage = global::RibbonDemo.Properties.Resources.addons32;
            this.ribbonButton5.Name = "ribbonButton5";
            this.ribbonButton5.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton5.SmallImage")));
            this.ribbonButton5.Text = "ribbonButton5";
            // 
            // ribbonPanel5
            // 
            this.ribbonPanel5.Items.Add(this.ribbonButton6);
            this.ribbonPanel5.Name = "ribbonPanel5";
            this.ribbonPanel5.Text = "DropDown Scroolbar Test";
            // 
            // ribbonButton6
            // 
            this.ribbonButton6.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.Image")));
            this.ribbonButton6.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.LargeImage")));
            this.ribbonButton6.Name = "ribbonButton6";
            this.ribbonButton6.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.SmallImage")));
            this.ribbonButton6.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.ribbonButton6.Text = "A lot of Items";
            // 
            // ribbonTab2
            // 
            this.ribbonTab2.Name = "ribbonTab2";
            this.ribbonTab2.Text = "ribbonTab2";
            // 
            // TestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1409, 416);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ribbon1);
            this.KeyPreview = true;
            this.Margin = new Majorsilence.Forms.Padding(4, 4, 4, 4);
            this.Name = "TestForm";
            this.StartPosition = Majorsilence.Forms.FormStartPosition.CenterScreen;
            this.Text = "TestForm";
            this.Load += new System.EventHandler(this.TestForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Ribbon ribbon1;
        private RibbonTab ribbonTab1;
        private RibbonPanel ribbonPanel1;
        private RibbonComboBox ribbonComboBox1;
        private RibbonComboBox ribbonComboBox2;
        private RibbonButton ribbonButton1;
        private RibbonButton ribbonButton2;
        private RibbonPanel ribbonPanel2;
        private RibbonUpDown ribbonUpDown1;
        private RibbonPanel ribbonPanel3;
        private RibbonCheckBox ribbonCheckBox1;
        private RibbonCheckBox ribbonCheckBox2;
        private RibbonButton ribbonButton3;
        private RibbonSeparator ribbonSeparator1;
        private RibbonTextBox ribbonTextBox1;
        private RibbonTab ribbonTab2;
        private RibbonCheckBox ribbonCheckBox3;
        private RibbonCheckBox ribbonCheckBox4;
        private RibbonOrbMenuItem ribbonOrbMenuItem1;
        private Button button1;
        private RibbonSeparator ribbonSeparator2;
        private RibbonButton ribbonButton4;
        private RibbonPanel ribbonPanel4;
        private RibbonButton ribbonButton5;
        private Button button2;
        private Button button3;
        private RibbonPanel ribbonPanel5;
        private RibbonButton ribbonButton6;
    }
}