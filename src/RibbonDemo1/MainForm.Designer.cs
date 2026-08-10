using System.ComponentModel;
using Majorsilence.Forms.Ribbons;
using Ribbon = Majorsilence.Forms.Ribbons.Ribbon;
using RibbonItemGroup = Majorsilence.Forms.Ribbons.RibbonItemGroup;
using Majorsilence.Forms;

namespace RibbonDemo
{
    partial class MainForm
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
            Majorsilence.Forms.ComponentResourceManager resources = new Majorsilence.Forms.ComponentResourceManager(typeof(MainForm));
            this.ribbon1 = new Majorsilence.Forms.Ribbons.Ribbon();
            this.ribbonOrbMenuItem1 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbMenuItem2 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbMenuItem3 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbMenuItem4 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonSeparator6 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonDescriptionMenuItem1 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonDescriptionMenuItem2 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonDescriptionMenuItem3 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonDescriptionMenuItem4 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonDescriptionMenuItem5 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonSeparator3 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonOrbMenuItem5 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonSeparator5 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonDescriptionMenuItem6 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonDescriptionMenuItem7 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonDescriptionMenuItem8 = new Majorsilence.Forms.Ribbons.RibbonDescriptionMenuItem();
            this.ribbonOrbMenuItem6 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbMenuItem7 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbMenuItem8 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonSeparator4 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonOrbMenuItem9 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbOptionButton1 = new Majorsilence.Forms.Ribbons.RibbonOrbOptionButton();
            this.ribbonOrbOptionButton2 = new Majorsilence.Forms.Ribbons.RibbonOrbOptionButton();
            this.ribbonOrbRecentItem1 = new Majorsilence.Forms.Ribbons.RibbonOrbRecentItem();
            this.ribbonOrbRecentItem2 = new Majorsilence.Forms.Ribbons.RibbonOrbRecentItem();
            this.ribbonOrbRecentItem3 = new Majorsilence.Forms.Ribbons.RibbonOrbRecentItem();
            this.dropDownButtonSave = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.dropDownButtonPrint = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.dropDownButtonUndo = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.dropDownButtonOpen = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton42 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton43 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton44 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton45 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonTab1 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel1 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton1 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton2 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton3 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton4 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonSeparator7 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonButton5 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton6 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton7 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel2 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonItemGroup1 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonComboBox1 = new Majorsilence.Forms.Ribbons.RibbonComboBox();
            this.ribbonComboBox2 = new Majorsilence.Forms.Ribbons.RibbonComboBox();
            this.ribbonItemGroup2 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton8 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton9 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup3 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton10 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup4 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton11 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton12 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton13 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton14 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton15 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton16 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton17 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton18 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton19 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton20 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton21 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton22 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup5 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonColorChooser1 = new Majorsilence.Forms.Ribbons.RibbonColorChooser();
            this.ribbonColorChooser2 = new Majorsilence.Forms.Ribbons.RibbonColorChooser();
            this.ribbonPanel3 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonItemGroup6 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton23 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton24 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton25 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup7 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton26 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton27 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup8 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton29 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup9 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton28 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup10 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonColorChooser3 = new Majorsilence.Forms.Ribbons.RibbonColorChooser();
            this.ribbonButton31 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup11 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton30 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup12 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton32 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton33 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton34 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton35 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel4 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.lst = new Majorsilence.Forms.Ribbons.RibbonButtonList();
            this.ribbonButton36 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton37 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.itemColors = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton38 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonSeparator2 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonButton41 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton39 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonSeparator1 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonButton40 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel5 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton46 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton47 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton48 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton49 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton50 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton51 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton52 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonTab2 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel6 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonPanel7 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonPanel8 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonTab3 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel9 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonPanel10 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.panelMain = new Majorsilence.Forms.Panel();
            this.label4 = new Majorsilence.Forms.Label();
            this.label3 = new Majorsilence.Forms.Label();
            this.label2 = new Majorsilence.Forms.Label();
            this.label1 = new Majorsilence.Forms.Label();
            this.ribbonLabel1 = new Majorsilence.Forms.Ribbons.RibbonLabel();
            this.ribbonLabel2 = new Majorsilence.Forms.Ribbons.RibbonLabel();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // ribbon1
            // 
            this.ribbon1.Cursor = Majorsilence.Forms.Cursors.IBeam;
            this.ribbon1.Font = new Majorsilence.Forms.Drawing.Font("Segoe UI", 9F);
            this.ribbon1.Location = new System.Drawing.Point(0, 0);
            this.ribbon1.Minimized = false;
            this.ribbon1.Name = "ribbon1";
            // 
            // 
            // 
            this.ribbon1.OrbDropDown.BorderRoundness = 8;
            this.ribbon1.OrbDropDown.Location = new System.Drawing.Point(0, 0);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem1);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem2);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem3);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem4);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonSeparator3);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem5);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem6);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem7);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem8);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonSeparator4);
            this.ribbon1.OrbDropDown.MenuItems.Add(this.ribbonOrbMenuItem9);
            this.ribbon1.OrbDropDown.Name = "";
            this.ribbon1.OrbDropDown.OptionItems.Add(this.ribbonOrbOptionButton1);
            this.ribbon1.OrbDropDown.OptionItems.Add(this.ribbonOrbOptionButton2);
            this.ribbon1.OrbDropDown.RecentItems.Add(this.ribbonOrbRecentItem1);
            this.ribbon1.OrbDropDown.RecentItems.Add(this.ribbonOrbRecentItem2);
            this.ribbon1.OrbDropDown.RecentItems.Add(this.ribbonOrbRecentItem3);
            this.ribbon1.OrbDropDown.Size = new System.Drawing.Size(527, 474);
            this.ribbon1.OrbDropDown.TabIndex = 0;
            this.ribbon1.OrbStyle = Majorsilence.Forms.Ribbons.RibbonOrbStyle.Office_2010;
            this.ribbon1.OrbText = "FILE";
            // 
            // 
            // 
            this.ribbon1.QuickAccessToolbar.DropDownButtonItems.Add(this.dropDownButtonSave);
            this.ribbon1.QuickAccessToolbar.DropDownButtonItems.Add(this.dropDownButtonPrint);
            this.ribbon1.QuickAccessToolbar.DropDownButtonItems.Add(this.dropDownButtonUndo);
            this.ribbon1.QuickAccessToolbar.DropDownButtonItems.Add(this.dropDownButtonOpen);
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonButton42);
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonButton43);
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonButton44);
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonButton45);
            this.ribbon1.RibbonTabFont = new Majorsilence.Forms.Drawing.Font("Trebuchet MS", 9F);
            this.ribbon1.Size = new System.Drawing.Size(928, 150);
            this.ribbon1.TabIndex = 0;
            this.ribbon1.Tabs.Add(this.ribbonTab1);
            this.ribbon1.Tabs.Add(this.ribbonTab2);
            this.ribbon1.Tabs.Add(this.ribbonTab3);
            this.ribbon1.TabSpacing = 3;
            this.ribbon1.Text = "ribbon1";
            this.ribbon1.ThemeColor = Majorsilence.Forms.Ribbons.RibbonTheme.Blue_2010;
            // 
            // ribbonOrbMenuItem1
            // 
            this.ribbonOrbMenuItem1.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.Image")));
            this.ribbonOrbMenuItem1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.LargeImage")));
            this.ribbonOrbMenuItem1.Name = "ribbonOrbMenuItem1";
            this.ribbonOrbMenuItem1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.SmallImage")));
            this.ribbonOrbMenuItem1.Text = "New";
            // 
            // ribbonOrbMenuItem2
            // 
            this.ribbonOrbMenuItem2.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem2.Image")));
            this.ribbonOrbMenuItem2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem2.LargeImage")));
            this.ribbonOrbMenuItem2.Name = "ribbonOrbMenuItem2";
            this.ribbonOrbMenuItem2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem2.SmallImage")));
            this.ribbonOrbMenuItem2.Text = "Open";
            // 
            // ribbonOrbMenuItem3
            // 
            this.ribbonOrbMenuItem3.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem3.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem3.Image")));
            this.ribbonOrbMenuItem3.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem3.LargeImage")));
            this.ribbonOrbMenuItem3.Name = "ribbonOrbMenuItem3";
            this.ribbonOrbMenuItem3.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem3.SmallImage")));
            this.ribbonOrbMenuItem3.Text = "Save";
            // 
            // ribbonOrbMenuItem4
            // 
            this.ribbonOrbMenuItem4.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem4.DropDownItems.Add(this.ribbonSeparator6);
            this.ribbonOrbMenuItem4.DropDownItems.Add(this.ribbonDescriptionMenuItem1);
            this.ribbonOrbMenuItem4.DropDownItems.Add(this.ribbonDescriptionMenuItem2);
            this.ribbonOrbMenuItem4.DropDownItems.Add(this.ribbonDescriptionMenuItem3);
            this.ribbonOrbMenuItem4.DropDownItems.Add(this.ribbonDescriptionMenuItem4);
            this.ribbonOrbMenuItem4.DropDownItems.Add(this.ribbonDescriptionMenuItem5);
            this.ribbonOrbMenuItem4.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem4.Image")));
            this.ribbonOrbMenuItem4.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem4.LargeImage")));
            this.ribbonOrbMenuItem4.Name = "ribbonOrbMenuItem4";
            this.ribbonOrbMenuItem4.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem4.SmallImage")));
            this.ribbonOrbMenuItem4.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonOrbMenuItem4.Text = "Save as";
            // 
            // ribbonSeparator6
            // 
            this.ribbonSeparator6.Name = "ribbonSeparator6";
            this.ribbonSeparator6.Text = "Save a copy of the document";
            // 
            // ribbonDescriptionMenuItem1
            // 
            this.ribbonDescriptionMenuItem1.Description = "Save the document in the default file format";
            this.ribbonDescriptionMenuItem1.DescriptionBounds = new System.Drawing.Rectangle(46, 24, 315, 28);
            this.ribbonDescriptionMenuItem1.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem1.Image = global::RibbonDemo.Properties.Resources.worddocument32;
            this.ribbonDescriptionMenuItem1.LargeImage = global::RibbonDemo.Properties.Resources.worddocument32;
            this.ribbonDescriptionMenuItem1.Name = "ribbonDescriptionMenuItem1";
            this.ribbonDescriptionMenuItem1.SmallImage = global::RibbonDemo.Properties.Resources.worddocument32;
            this.ribbonDescriptionMenuItem1.Text = "Word Document";
            // 
            // ribbonDescriptionMenuItem2
            // 
            this.ribbonDescriptionMenuItem2.Description = "Save the document as a template that can be used to format future documents";
            this.ribbonDescriptionMenuItem2.DescriptionBounds = new System.Drawing.Rectangle(46, 76, 315, 28);
            this.ribbonDescriptionMenuItem2.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem2.Image = global::RibbonDemo.Properties.Resources.wordtemplate32;
            this.ribbonDescriptionMenuItem2.LargeImage = global::RibbonDemo.Properties.Resources.wordtemplate32;
            this.ribbonDescriptionMenuItem2.Name = "ribbonDescriptionMenuItem2";
            this.ribbonDescriptionMenuItem2.SmallImage = global::RibbonDemo.Properties.Resources.wordtemplate32;
            this.ribbonDescriptionMenuItem2.Text = "Word Template";
            // 
            // ribbonDescriptionMenuItem3
            // 
            this.ribbonDescriptionMenuItem3.Description = "Save a copy of the document that is fully compatible with  Word 93 - 2007";
            this.ribbonDescriptionMenuItem3.DescriptionBounds = new System.Drawing.Rectangle(46, 128, 315, 28);
            this.ribbonDescriptionMenuItem3.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem3.Image = global::RibbonDemo.Properties.Resources.word2003doc32;
            this.ribbonDescriptionMenuItem3.LargeImage = global::RibbonDemo.Properties.Resources.word2003doc32;
            this.ribbonDescriptionMenuItem3.Name = "ribbonDescriptionMenuItem3";
            this.ribbonDescriptionMenuItem3.SmallImage = global::RibbonDemo.Properties.Resources.word2003doc32;
            this.ribbonDescriptionMenuItem3.Text = "Word 97 - 2003";
            // 
            // ribbonDescriptionMenuItem4
            // 
            this.ribbonDescriptionMenuItem4.Description = "Learn about add-ins to save to other formats like XPS or PDF";
            this.ribbonDescriptionMenuItem4.DescriptionBounds = new System.Drawing.Rectangle(46, 180, 315, 28);
            this.ribbonDescriptionMenuItem4.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem4.Image = global::RibbonDemo.Properties.Resources.addons32;
            this.ribbonDescriptionMenuItem4.LargeImage = global::RibbonDemo.Properties.Resources.addons32;
            this.ribbonDescriptionMenuItem4.Name = "ribbonDescriptionMenuItem4";
            this.ribbonDescriptionMenuItem4.SmallImage = global::RibbonDemo.Properties.Resources.addons32;
            this.ribbonDescriptionMenuItem4.Text = "Find add-ins for other file formats";
            // 
            // ribbonDescriptionMenuItem5
            // 
            this.ribbonDescriptionMenuItem5.Description = "Open the save as dialog to choose between the all available formats to save.";
            this.ribbonDescriptionMenuItem5.DescriptionBounds = new System.Drawing.Rectangle(46, 232, 315, 28);
            this.ribbonDescriptionMenuItem5.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem5.Image = global::RibbonDemo.Properties.Resources.saveas321;
            this.ribbonDescriptionMenuItem5.LargeImage = global::RibbonDemo.Properties.Resources.saveas321;
            this.ribbonDescriptionMenuItem5.Name = "ribbonDescriptionMenuItem5";
            this.ribbonDescriptionMenuItem5.SmallImage = global::RibbonDemo.Properties.Resources.saveas321;
            this.ribbonDescriptionMenuItem5.Text = "Other Formats";
            // 
            // ribbonSeparator3
            // 
            this.ribbonSeparator3.Name = "ribbonSeparator3";
            // 
            // ribbonOrbMenuItem5
            // 
            this.ribbonOrbMenuItem5.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem5.DropDownItems.Add(this.ribbonSeparator5);
            this.ribbonOrbMenuItem5.DropDownItems.Add(this.ribbonDescriptionMenuItem6);
            this.ribbonOrbMenuItem5.DropDownItems.Add(this.ribbonDescriptionMenuItem7);
            this.ribbonOrbMenuItem5.DropDownItems.Add(this.ribbonDescriptionMenuItem8);
            this.ribbonOrbMenuItem5.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem5.Image")));
            this.ribbonOrbMenuItem5.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem5.LargeImage")));
            this.ribbonOrbMenuItem5.Name = "ribbonOrbMenuItem5";
            this.ribbonOrbMenuItem5.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem5.SmallImage")));
            this.ribbonOrbMenuItem5.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonOrbMenuItem5.Text = "Print";
            // 
            // ribbonSeparator5
            // 
            this.ribbonSeparator5.Name = "ribbonSeparator5";
            this.ribbonSeparator5.Text = "Preview and print the document";
            // 
            // ribbonDescriptionMenuItem6
            // 
            this.ribbonDescriptionMenuItem6.Description = "Select a printer, number of copies and other options before printing";
            this.ribbonDescriptionMenuItem6.DescriptionBounds = new System.Drawing.Rectangle(46, 45, 315, 28);
            this.ribbonDescriptionMenuItem6.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem6.Image = global::RibbonDemo.Properties.Resources.print321;
            this.ribbonDescriptionMenuItem6.LargeImage = global::RibbonDemo.Properties.Resources.print321;
            this.ribbonDescriptionMenuItem6.Name = "ribbonDescriptionMenuItem6";
            this.ribbonDescriptionMenuItem6.SmallImage = global::RibbonDemo.Properties.Resources.print321;
            this.ribbonDescriptionMenuItem6.Text = "Print";
            // 
            // ribbonDescriptionMenuItem7
            // 
            this.ribbonDescriptionMenuItem7.Description = "Send the document directly to the printer without making changes";
            this.ribbonDescriptionMenuItem7.DescriptionBounds = new System.Drawing.Rectangle(46, 97, 315, 28);
            this.ribbonDescriptionMenuItem7.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem7.Image = global::RibbonDemo.Properties.Resources.printquick32;
            this.ribbonDescriptionMenuItem7.LargeImage = global::RibbonDemo.Properties.Resources.printquick32;
            this.ribbonDescriptionMenuItem7.Name = "ribbonDescriptionMenuItem7";
            this.ribbonDescriptionMenuItem7.SmallImage = global::RibbonDemo.Properties.Resources.printquick32;
            this.ribbonDescriptionMenuItem7.Text = "Quick Print";
            // 
            // ribbonDescriptionMenuItem8
            // 
            this.ribbonDescriptionMenuItem8.Description = "Preview and make changes to pages before printing.";
            this.ribbonDescriptionMenuItem8.DescriptionBounds = new System.Drawing.Rectangle(46, 149, 315, 28);
            this.ribbonDescriptionMenuItem8.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonDescriptionMenuItem8.Image = global::RibbonDemo.Properties.Resources.printpreview32;
            this.ribbonDescriptionMenuItem8.LargeImage = global::RibbonDemo.Properties.Resources.printpreview32;
            this.ribbonDescriptionMenuItem8.Name = "ribbonDescriptionMenuItem8";
            this.ribbonDescriptionMenuItem8.SmallImage = global::RibbonDemo.Properties.Resources.printpreview32;
            this.ribbonDescriptionMenuItem8.Text = "Print Preview";
            // 
            // ribbonOrbMenuItem6
            // 
            this.ribbonOrbMenuItem6.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem6.Image = global::RibbonDemo.Properties.Resources.prepare32;
            this.ribbonOrbMenuItem6.LargeImage = global::RibbonDemo.Properties.Resources.prepare32;
            this.ribbonOrbMenuItem6.Name = "ribbonOrbMenuItem6";
            this.ribbonOrbMenuItem6.SmallImage = global::RibbonDemo.Properties.Resources.prepare32;
            this.ribbonOrbMenuItem6.Text = "Prepare";
            // 
            // ribbonOrbMenuItem7
            // 
            this.ribbonOrbMenuItem7.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem7.Image = global::RibbonDemo.Properties.Resources.send32;
            this.ribbonOrbMenuItem7.LargeImage = global::RibbonDemo.Properties.Resources.send32;
            this.ribbonOrbMenuItem7.Name = "ribbonOrbMenuItem7";
            this.ribbonOrbMenuItem7.SmallImage = global::RibbonDemo.Properties.Resources.send32;
            this.ribbonOrbMenuItem7.Text = "Send";
            // 
            // ribbonOrbMenuItem8
            // 
            this.ribbonOrbMenuItem8.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem8.Image = global::RibbonDemo.Properties.Resources.publish32;
            this.ribbonOrbMenuItem8.LargeImage = global::RibbonDemo.Properties.Resources.publish32;
            this.ribbonOrbMenuItem8.Name = "ribbonOrbMenuItem8";
            this.ribbonOrbMenuItem8.SmallImage = global::RibbonDemo.Properties.Resources.publish32;
            this.ribbonOrbMenuItem8.Text = "Publish";
            // 
            // ribbonSeparator4
            // 
            this.ribbonSeparator4.Name = "ribbonSeparator4";
            // 
            // ribbonOrbMenuItem9
            // 
            this.ribbonOrbMenuItem9.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem9.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem9.Image")));
            this.ribbonOrbMenuItem9.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem9.LargeImage")));
            this.ribbonOrbMenuItem9.Name = "ribbonOrbMenuItem9";
            this.ribbonOrbMenuItem9.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem9.SmallImage")));
            this.ribbonOrbMenuItem9.Text = "Close";
            // 
            // ribbonOrbOptionButton1
            // 
            this.ribbonOrbOptionButton1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton1.Image")));
            this.ribbonOrbOptionButton1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton1.LargeImage")));
            this.ribbonOrbOptionButton1.Name = "ribbonOrbOptionButton1";
            this.ribbonOrbOptionButton1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton1.SmallImage")));
            this.ribbonOrbOptionButton1.Text = "Exit Ribbon Demo";
            this.ribbonOrbOptionButton1.Click += new System.EventHandler(this.ribbonOrbOptionButton1_Click);
            // 
            // ribbonOrbOptionButton2
            // 
            this.ribbonOrbOptionButton2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton2.Image")));
            this.ribbonOrbOptionButton2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton2.LargeImage")));
            this.ribbonOrbOptionButton2.Name = "ribbonOrbOptionButton2";
            this.ribbonOrbOptionButton2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton2.SmallImage")));
            this.ribbonOrbOptionButton2.Text = "Ribbon Demo Options";
            // 
            // ribbonOrbRecentItem1
            // 
            this.ribbonOrbRecentItem1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem1.Image")));
            this.ribbonOrbRecentItem1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem1.LargeImage")));
            this.ribbonOrbRecentItem1.Name = "ribbonOrbRecentItem1";
            this.ribbonOrbRecentItem1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem1.SmallImage")));
            this.ribbonOrbRecentItem1.Text = "Recent Document 1";
            // 
            // ribbonOrbRecentItem2
            // 
            this.ribbonOrbRecentItem2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem2.Image")));
            this.ribbonOrbRecentItem2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem2.LargeImage")));
            this.ribbonOrbRecentItem2.Name = "ribbonOrbRecentItem2";
            this.ribbonOrbRecentItem2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem2.SmallImage")));
            this.ribbonOrbRecentItem2.Text = "Recent Document 2";
            // 
            // ribbonOrbRecentItem3
            // 
            this.ribbonOrbRecentItem3.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem3.Image")));
            this.ribbonOrbRecentItem3.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem3.LargeImage")));
            this.ribbonOrbRecentItem3.Name = "ribbonOrbRecentItem3";
            this.ribbonOrbRecentItem3.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem3.SmallImage")));
            this.ribbonOrbRecentItem3.Text = "Recent Document 3";
            // 
            // dropDownButtonSave
            // 
            this.dropDownButtonSave.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.dropDownButtonSave.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonSave.Image")));
            this.dropDownButtonSave.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonSave.LargeImage")));
            this.dropDownButtonSave.Name = "dropDownButtonSave";
            this.dropDownButtonSave.SmallImage = global::RibbonDemo.Properties.Resources.exit16;
            this.dropDownButtonSave.Text = "Save";
            this.dropDownButtonSave.Click += new System.EventHandler(this.dropDownButtonSave_Click);
            // 
            // dropDownButtonPrint
            // 
            this.dropDownButtonPrint.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.dropDownButtonPrint.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonPrint.Image")));
            this.dropDownButtonPrint.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonPrint.LargeImage")));
            this.dropDownButtonPrint.Name = "dropDownButtonPrint";
            this.dropDownButtonPrint.SmallImage = global::RibbonDemo.Properties.Resources.exit16;
            this.dropDownButtonPrint.Text = "Print";
            this.dropDownButtonPrint.Click += new System.EventHandler(this.dropDownButtonPrint_Click);
            // 
            // dropDownButtonUndo
            // 
            this.dropDownButtonUndo.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.dropDownButtonUndo.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonUndo.Image")));
            this.dropDownButtonUndo.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonUndo.LargeImage")));
            this.dropDownButtonUndo.Name = "dropDownButtonUndo";
            this.dropDownButtonUndo.SmallImage = global::RibbonDemo.Properties.Resources.exit16;
            this.dropDownButtonUndo.Text = "Undo";
            this.dropDownButtonUndo.Click += new System.EventHandler(this.dropDownButtonUndo_Click);
            // 
            // dropDownButtonOpen
            // 
            this.dropDownButtonOpen.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.dropDownButtonOpen.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonOpen.Image")));
            this.dropDownButtonOpen.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("dropDownButtonOpen.LargeImage")));
            this.dropDownButtonOpen.Name = "dropDownButtonOpen";
            this.dropDownButtonOpen.SmallImage = global::RibbonDemo.Properties.Resources.exit16;
            this.dropDownButtonOpen.Text = "Open";
            this.dropDownButtonOpen.Click += new System.EventHandler(this.dropDownButtonOpen_Click);
            // 
            // ribbonButton42
            // 
            this.ribbonButton42.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton42.Image")));
            this.ribbonButton42.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton42.LargeImage")));
            this.ribbonButton42.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton42.Name = "ribbonButton42";
            this.ribbonButton42.SmallImage = global::RibbonDemo.Properties.Resources.save16;
            this.ribbonButton42.Text = "ribbonButton42";
            this.ribbonButton42.ToolTip = "Save";
            // 
            // ribbonButton43
            // 
            this.ribbonButton43.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton43.Image")));
            this.ribbonButton43.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton43.LargeImage")));
            this.ribbonButton43.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton43.Name = "ribbonButton43";
            this.ribbonButton43.SmallImage = global::RibbonDemo.Properties.Resources.printquick16;
            this.ribbonButton43.Text = "ribbonButton43";
            this.ribbonButton43.ToolTip = "Print";
            // 
            // ribbonButton44
            // 
            this.ribbonButton44.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton44.Image")));
            this.ribbonButton44.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton44.LargeImage")));
            this.ribbonButton44.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton44.Name = "ribbonButton44";
            this.ribbonButton44.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton44.SmallImage")));
            this.ribbonButton44.Text = "ribbonButton44";
            this.ribbonButton44.ToolTip = "Undo";
            // 
            // ribbonButton45
            // 
            this.ribbonButton45.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton45.Image")));
            this.ribbonButton45.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton45.LargeImage")));
            this.ribbonButton45.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton45.Name = "ribbonButton45";
            this.ribbonButton45.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton45.SmallImage")));
            this.ribbonButton45.Text = "ribbonButton45";
            this.ribbonButton45.ToolTip = "Open";
            // 
            // ribbonTab1
            // 
            this.ribbonTab1.Name = "ribbonTab1";
            this.ribbonTab1.Panels.Add(this.ribbonPanel1);
            this.ribbonTab1.Panels.Add(this.ribbonPanel2);
            this.ribbonTab1.Panels.Add(this.ribbonPanel3);
            this.ribbonTab1.Panels.Add(this.ribbonPanel4);
            this.ribbonTab1.Panels.Add(this.ribbonPanel5);
            this.ribbonTab1.Text = "Home";
            // 
            // ribbonPanel1
            // 
            this.ribbonPanel1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonPanel1.Image")));
            this.ribbonPanel1.Items.Add(this.ribbonButton1);
            this.ribbonPanel1.Items.Add(this.ribbonSeparator7);
            this.ribbonPanel1.Items.Add(this.ribbonButton5);
            this.ribbonPanel1.Items.Add(this.ribbonButton6);
            this.ribbonPanel1.Items.Add(this.ribbonButton7);
            this.ribbonPanel1.Name = "ribbonPanel1";
            this.ribbonPanel1.Text = "Clipboard";
            // 
            // ribbonButton1
            // 
            this.ribbonButton1.DropDownItems.Add(this.ribbonButton2);
            this.ribbonButton1.DropDownItems.Add(this.ribbonButton3);
            this.ribbonButton1.DropDownItems.Add(this.ribbonButton4);
            this.ribbonButton1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.Image")));
            this.ribbonButton1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.LargeImage")));
            this.ribbonButton1.MinSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Large;
            this.ribbonButton1.Name = "ribbonButton1";
            this.ribbonButton1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.SmallImage")));
            this.ribbonButton1.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton1.Text = "Paste";
            // 
            // ribbonButton2
            // 
            this.ribbonButton2.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.Image")));
            this.ribbonButton2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.LargeImage")));
            this.ribbonButton2.Name = "ribbonButton2";
            this.ribbonButton2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.SmallImage")));
            this.ribbonButton2.Text = "Paste";
            this.ribbonButton2.Click += new System.EventHandler(this.ribbonButton2_Click);
            // 
            // ribbonButton3
            // 
            this.ribbonButton3.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton3.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton3.Image")));
            this.ribbonButton3.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton3.LargeImage")));
            this.ribbonButton3.Name = "ribbonButton3";
            this.ribbonButton3.SmallImage = global::RibbonDemo.Properties.Resources.pastespecial16;
            this.ribbonButton3.Text = "Paste special...";
            // 
            // ribbonButton4
            // 
            this.ribbonButton4.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton4.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton4.Image")));
            this.ribbonButton4.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton4.LargeImage")));
            this.ribbonButton4.Name = "ribbonButton4";
            this.ribbonButton4.SmallImage = global::RibbonDemo.Properties.Resources.pastelink16;
            this.ribbonButton4.Text = "Paste as link";
            // 
            // ribbonSeparator7
            // 
            this.ribbonSeparator7.Name = "ribbonSeparator7";
            // 
            // ribbonButton5
            // 
            this.ribbonButton5.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton5.Image")));
            this.ribbonButton5.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton5.LargeImage")));
            this.ribbonButton5.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton5.Name = "ribbonButton5";
            this.ribbonButton5.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton5.SmallImage")));
            this.ribbonButton5.Text = "Cut";
            this.ribbonButton5.Click += new System.EventHandler(this.ribbonButton5_Click);
            // 
            // ribbonButton6
            // 
            this.ribbonButton6.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.Image")));
            this.ribbonButton6.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.LargeImage")));
            this.ribbonButton6.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton6.Name = "ribbonButton6";
            this.ribbonButton6.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.SmallImage")));
            this.ribbonButton6.Text = "Copy";
            // 
            // ribbonButton7
            // 
            this.ribbonButton7.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton7.Image")));
            this.ribbonButton7.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton7.LargeImage")));
            this.ribbonButton7.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton7.Name = "ribbonButton7";
            this.ribbonButton7.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton7.SmallImage")));
            this.ribbonButton7.Text = "Paste";
            // 
            // ribbonPanel2
            // 
            this.ribbonPanel2.FlowsTo = Majorsilence.Forms.Ribbons.RibbonPanelFlowDirection.Right;
            this.ribbonPanel2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonPanel2.Image")));
            this.ribbonPanel2.Items.Add(this.ribbonItemGroup1);
            this.ribbonPanel2.Items.Add(this.ribbonItemGroup2);
            this.ribbonPanel2.Items.Add(this.ribbonItemGroup3);
            this.ribbonPanel2.Items.Add(this.ribbonItemGroup4);
            this.ribbonPanel2.Items.Add(this.ribbonItemGroup5);
            this.ribbonPanel2.Name = "ribbonPanel2";
            this.ribbonPanel2.Text = "Font";
            // 
            // ribbonItemGroup1
            // 
            this.ribbonItemGroup1.DrawBackground = false;
            this.ribbonItemGroup1.Items.Add(this.ribbonComboBox1);
            this.ribbonItemGroup1.Items.Add(this.ribbonComboBox2);
            this.ribbonItemGroup1.Name = "ribbonItemGroup1";
            this.ribbonItemGroup1.Text = "ribbonItemGroup1";
            // 
            // ribbonComboBox1
            // 
            this.ribbonComboBox1.DropDownItems.Add(this.ribbonLabel1);
            this.ribbonComboBox1.DropDownItems.Add(this.ribbonLabel2);
            this.ribbonComboBox1.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonComboBox1.Name = "ribbonComboBox1";
            this.ribbonComboBox1.SelectedIndex = 0;
            this.ribbonComboBox1.Text = "ribbonComboBox1";
            this.ribbonComboBox1.TextBoxText = "Verdana";
            this.ribbonComboBox1.TextBoxWidth = 160;
            // 
            // ribbonComboBox2
            // 
            this.ribbonComboBox2.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonComboBox2.Name = "ribbonComboBox2";
            this.ribbonComboBox2.SelectedIndex = -1;
            this.ribbonComboBox2.Text = "ribbonComboBox2";
            this.ribbonComboBox2.TextBoxText = "11";
            this.ribbonComboBox2.TextBoxWidth = 40;
            // 
            // ribbonItemGroup2
            // 
            this.ribbonItemGroup2.Items.Add(this.ribbonButton8);
            this.ribbonItemGroup2.Items.Add(this.ribbonButton9);
            this.ribbonItemGroup2.Name = "ribbonItemGroup2";
            this.ribbonItemGroup2.Text = "ribbonItemGroup2";
            // 
            // ribbonButton8
            // 
            this.ribbonButton8.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton8.Image")));
            this.ribbonButton8.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton8.LargeImage")));
            this.ribbonButton8.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton8.Name = "ribbonButton8";
            this.ribbonButton8.SmallImage = global::RibbonDemo.Properties.Resources.fontsizeincrease16;
            this.ribbonButton8.Text = "ribbonButton8";
            // 
            // ribbonButton9
            // 
            this.ribbonButton9.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton9.Image")));
            this.ribbonButton9.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton9.LargeImage")));
            this.ribbonButton9.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton9.Name = "ribbonButton9";
            this.ribbonButton9.SmallImage = global::RibbonDemo.Properties.Resources.fontsizedecrease16;
            this.ribbonButton9.Text = "ribbonButton9";
            // 
            // ribbonItemGroup3
            // 
            this.ribbonItemGroup3.Items.Add(this.ribbonButton10);
            this.ribbonItemGroup3.Name = "ribbonItemGroup3";
            this.ribbonItemGroup3.Text = "ribbonItemGroup3";
            // 
            // ribbonButton10
            // 
            this.ribbonButton10.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton10.Image")));
            this.ribbonButton10.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton10.LargeImage")));
            this.ribbonButton10.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton10.Name = "ribbonButton10";
            this.ribbonButton10.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton10.SmallImage")));
            this.ribbonButton10.Text = "ribbonButton10";
            // 
            // ribbonItemGroup4
            // 
            this.ribbonItemGroup4.Items.Add(this.ribbonButton11);
            this.ribbonItemGroup4.Items.Add(this.ribbonButton12);
            this.ribbonItemGroup4.Items.Add(this.ribbonButton13);
            this.ribbonItemGroup4.Items.Add(this.ribbonButton14);
            this.ribbonItemGroup4.Items.Add(this.ribbonButton15);
            this.ribbonItemGroup4.Items.Add(this.ribbonButton16);
            this.ribbonItemGroup4.Items.Add(this.ribbonButton17);
            this.ribbonItemGroup4.Name = "ribbonItemGroup4";
            this.ribbonItemGroup4.Text = "ribbonItemGroup4";
            // 
            // ribbonButton11
            // 
            this.ribbonButton11.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton11.Image")));
            this.ribbonButton11.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton11.LargeImage")));
            this.ribbonButton11.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton11.Name = "ribbonButton11";
            this.ribbonButton11.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton11.SmallImage")));
            this.ribbonButton11.Text = "ribbonButton11";
            // 
            // ribbonButton12
            // 
            this.ribbonButton12.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton12.Image")));
            this.ribbonButton12.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton12.LargeImage")));
            this.ribbonButton12.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton12.Name = "ribbonButton12";
            this.ribbonButton12.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton12.SmallImage")));
            this.ribbonButton12.Text = "ribbonButton12";
            // 
            // ribbonButton13
            // 
            this.ribbonButton13.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton13.Image")));
            this.ribbonButton13.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton13.LargeImage")));
            this.ribbonButton13.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton13.Name = "ribbonButton13";
            this.ribbonButton13.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton13.SmallImage")));
            this.ribbonButton13.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton13.Text = "ribbonButton13";
            // 
            // ribbonButton14
            // 
            this.ribbonButton14.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton14.Image")));
            this.ribbonButton14.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton14.LargeImage")));
            this.ribbonButton14.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton14.Name = "ribbonButton14";
            this.ribbonButton14.SmallImage = global::RibbonDemo.Properties.Resources.strikethru16;
            this.ribbonButton14.Text = "ribbonButton14";
            // 
            // ribbonButton15
            // 
            this.ribbonButton15.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton15.Image")));
            this.ribbonButton15.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton15.LargeImage")));
            this.ribbonButton15.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton15.Name = "ribbonButton15";
            this.ribbonButton15.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton15.SmallImage")));
            this.ribbonButton15.Text = "ribbonButton15";
            // 
            // ribbonButton16
            // 
            this.ribbonButton16.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton16.Image")));
            this.ribbonButton16.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton16.LargeImage")));
            this.ribbonButton16.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton16.Name = "ribbonButton16";
            this.ribbonButton16.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton16.SmallImage")));
            this.ribbonButton16.Text = "ribbonButton16";
            // 
            // ribbonButton17
            // 
            this.ribbonButton17.DropDownItems.Add(this.ribbonButton18);
            this.ribbonButton17.DropDownItems.Add(this.ribbonButton19);
            this.ribbonButton17.DropDownItems.Add(this.ribbonButton20);
            this.ribbonButton17.DropDownItems.Add(this.ribbonButton21);
            this.ribbonButton17.DropDownItems.Add(this.ribbonButton22);
            this.ribbonButton17.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton17.Image")));
            this.ribbonButton17.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton17.LargeImage")));
            this.ribbonButton17.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton17.Name = "ribbonButton17";
            this.ribbonButton17.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton17.SmallImage")));
            this.ribbonButton17.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.ribbonButton17.Text = "ribbonButton17";
            // 
            // ribbonButton18
            // 
            this.ribbonButton18.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton18.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton18.Image")));
            this.ribbonButton18.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton18.LargeImage")));
            this.ribbonButton18.Name = "ribbonButton18";
            this.ribbonButton18.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton18.SmallImage")));
            this.ribbonButton18.Text = "Sentence case.";
            // 
            // ribbonButton19
            // 
            this.ribbonButton19.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton19.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton19.Image")));
            this.ribbonButton19.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton19.LargeImage")));
            this.ribbonButton19.Name = "ribbonButton19";
            this.ribbonButton19.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton19.SmallImage")));
            this.ribbonButton19.Text = "lowercase";
            // 
            // ribbonButton20
            // 
            this.ribbonButton20.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton20.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton20.Image")));
            this.ribbonButton20.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton20.LargeImage")));
            this.ribbonButton20.Name = "ribbonButton20";
            this.ribbonButton20.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton20.SmallImage")));
            this.ribbonButton20.Text = "UPPERCASE";
            // 
            // ribbonButton21
            // 
            this.ribbonButton21.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton21.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton21.Image")));
            this.ribbonButton21.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton21.LargeImage")));
            this.ribbonButton21.Name = "ribbonButton21";
            this.ribbonButton21.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton21.SmallImage")));
            this.ribbonButton21.Text = "Capitalize Each Word";
            // 
            // ribbonButton22
            // 
            this.ribbonButton22.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton22.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton22.Image")));
            this.ribbonButton22.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton22.LargeImage")));
            this.ribbonButton22.Name = "ribbonButton22";
            this.ribbonButton22.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton22.SmallImage")));
            this.ribbonButton22.Text = "tOGGLE cASE";
            // 
            // ribbonItemGroup5
            // 
            this.ribbonItemGroup5.Items.Add(this.ribbonColorChooser1);
            this.ribbonItemGroup5.Items.Add(this.ribbonColorChooser2);
            this.ribbonItemGroup5.Name = "ribbonItemGroup5";
            this.ribbonItemGroup5.Text = "ribbonItemGroup5";
            this.ribbonItemGroup5.Visible = false;
            // 
            // ribbonColorChooser1
            // 
            this.ribbonColorChooser1.Color = System.Drawing.Color.Yellow;
            this.ribbonColorChooser1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser1.Image")));
            this.ribbonColorChooser1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser1.LargeImage")));
            this.ribbonColorChooser1.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonColorChooser1.Name = "ribbonColorChooser1";
            this.ribbonColorChooser1.SmallImage = global::RibbonDemo.Properties.Resources.hilight16;
            this.ribbonColorChooser1.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonColorChooser1.Text = "ribbonColorChooser1";
            // 
            // ribbonColorChooser2
            // 
            this.ribbonColorChooser2.Color = System.Drawing.Color.Blue;
            this.ribbonColorChooser2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser2.Image")));
            this.ribbonColorChooser2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser2.LargeImage")));
            this.ribbonColorChooser2.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonColorChooser2.Name = "ribbonColorChooser2";
            this.ribbonColorChooser2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser2.SmallImage")));
            this.ribbonColorChooser2.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonColorChooser2.Text = "ribbonColorChooser2";
            // 
            // ribbonPanel3
            // 
            this.ribbonPanel3.FlowsTo = Majorsilence.Forms.Ribbons.RibbonPanelFlowDirection.Right;
            this.ribbonPanel3.Image = global::RibbonDemo.Properties.Resources.textaligncenter16;
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup6);
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup7);
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup8);
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup9);
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup10);
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup11);
            this.ribbonPanel3.Items.Add(this.ribbonItemGroup12);
            this.ribbonPanel3.Name = "ribbonPanel3";
            this.ribbonPanel3.Text = "Paragraph";
            // 
            // ribbonItemGroup6
            // 
            this.ribbonItemGroup6.Items.Add(this.ribbonButton23);
            this.ribbonItemGroup6.Items.Add(this.ribbonButton24);
            this.ribbonItemGroup6.Items.Add(this.ribbonButton25);
            this.ribbonItemGroup6.Name = "ribbonItemGroup6";
            this.ribbonItemGroup6.Text = "ribbonItemGroup6";
            // 
            // ribbonButton23
            // 
            this.ribbonButton23.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton23.Image")));
            this.ribbonButton23.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton23.LargeImage")));
            this.ribbonButton23.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton23.Name = "ribbonButton23";
            this.ribbonButton23.SmallImage = global::RibbonDemo.Properties.Resources.unorderedlist16;
            this.ribbonButton23.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton23.Text = "ribbonButton23";
            // 
            // ribbonButton24
            // 
            this.ribbonButton24.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton24.Image")));
            this.ribbonButton24.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton24.LargeImage")));
            this.ribbonButton24.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton24.Name = "ribbonButton24";
            this.ribbonButton24.SmallImage = global::RibbonDemo.Properties.Resources.orderedlist16;
            this.ribbonButton24.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton24.Text = "ribbonButton24";
            // 
            // ribbonButton25
            // 
            this.ribbonButton25.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton25.Image")));
            this.ribbonButton25.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton25.LargeImage")));
            this.ribbonButton25.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton25.Name = "ribbonButton25";
            this.ribbonButton25.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton25.SmallImage")));
            this.ribbonButton25.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.ribbonButton25.Text = "ribbonButton25";
            // 
            // ribbonItemGroup7
            // 
            this.ribbonItemGroup7.Items.Add(this.ribbonButton26);
            this.ribbonItemGroup7.Items.Add(this.ribbonButton27);
            this.ribbonItemGroup7.Name = "ribbonItemGroup7";
            this.ribbonItemGroup7.Text = "ribbonItemGroup7";
            // 
            // ribbonButton26
            // 
            this.ribbonButton26.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton26.Image")));
            this.ribbonButton26.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton26.LargeImage")));
            this.ribbonButton26.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton26.Name = "ribbonButton26";
            this.ribbonButton26.SmallImage = global::RibbonDemo.Properties.Resources.indentdecrease16;
            this.ribbonButton26.Text = "ribbonButton26";
            // 
            // ribbonButton27
            // 
            this.ribbonButton27.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton27.Image")));
            this.ribbonButton27.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton27.LargeImage")));
            this.ribbonButton27.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton27.Name = "ribbonButton27";
            this.ribbonButton27.SmallImage = global::RibbonDemo.Properties.Resources.indentincrease16;
            this.ribbonButton27.Text = "ribbonButton27";
            // 
            // ribbonItemGroup8
            // 
            this.ribbonItemGroup8.Items.Add(this.ribbonButton29);
            this.ribbonItemGroup8.Name = "ribbonItemGroup8";
            this.ribbonItemGroup8.Text = "ribbonItemGroup8";
            // 
            // ribbonButton29
            // 
            this.ribbonButton29.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton29.Image")));
            this.ribbonButton29.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton29.LargeImage")));
            this.ribbonButton29.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton29.Name = "ribbonButton29";
            this.ribbonButton29.SmallImage = global::RibbonDemo.Properties.Resources.invisiblechars16;
            this.ribbonButton29.Text = "ribbonButton29";
            // 
            // ribbonItemGroup9
            // 
            this.ribbonItemGroup9.Items.Add(this.ribbonButton28);
            this.ribbonItemGroup9.Name = "ribbonItemGroup9";
            this.ribbonItemGroup9.Text = "ribbonItemGroup9";
            // 
            // ribbonButton28
            // 
            this.ribbonButton28.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton28.Image")));
            this.ribbonButton28.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton28.LargeImage")));
            this.ribbonButton28.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton28.Name = "ribbonButton28";
            this.ribbonButton28.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton28.SmallImage")));
            this.ribbonButton28.Text = "ribbonButton28";
            // 
            // ribbonItemGroup10
            // 
            this.ribbonItemGroup10.Items.Add(this.ribbonColorChooser3);
            this.ribbonItemGroup10.Items.Add(this.ribbonButton31);
            this.ribbonItemGroup10.Name = "ribbonItemGroup10";
            this.ribbonItemGroup10.Text = "ribbonItemGroup10";
            // 
            // ribbonColorChooser3
            // 
            this.ribbonColorChooser3.Color = System.Drawing.Color.Transparent;
            this.ribbonColorChooser3.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser3.Image")));
            this.ribbonColorChooser3.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser3.LargeImage")));
            this.ribbonColorChooser3.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonColorChooser3.Name = "ribbonColorChooser3";
            this.ribbonColorChooser3.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonColorChooser3.SmallImage")));
            this.ribbonColorChooser3.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonColorChooser3.Text = "ribbonColorChooser3";
            // 
            // ribbonButton31
            // 
            this.ribbonButton31.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton31.Image")));
            this.ribbonButton31.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton31.LargeImage")));
            this.ribbonButton31.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton31.Name = "ribbonButton31";
            this.ribbonButton31.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton31.SmallImage")));
            this.ribbonButton31.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton31.Text = "ribbonButton31";
            // 
            // ribbonItemGroup11
            // 
            this.ribbonItemGroup11.Items.Add(this.ribbonButton30);
            this.ribbonItemGroup11.Name = "ribbonItemGroup11";
            this.ribbonItemGroup11.Text = "ribbonItemGroup11";
            // 
            // ribbonButton30
            // 
            this.ribbonButton30.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton30.Image")));
            this.ribbonButton30.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton30.LargeImage")));
            this.ribbonButton30.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton30.Name = "ribbonButton30";
            this.ribbonButton30.SmallImage = global::RibbonDemo.Properties.Resources.paragraphspacing16;
            this.ribbonButton30.Text = "ribbonButton30";
            // 
            // ribbonItemGroup12
            // 
            this.ribbonItemGroup12.Items.Add(this.ribbonButton32);
            this.ribbonItemGroup12.Items.Add(this.ribbonButton33);
            this.ribbonItemGroup12.Items.Add(this.ribbonButton34);
            this.ribbonItemGroup12.Items.Add(this.ribbonButton35);
            this.ribbonItemGroup12.Name = "ribbonItemGroup12";
            this.ribbonItemGroup12.Text = "ribbonItemGroup12";
            // 
            // ribbonButton32
            // 
            this.ribbonButton32.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton32.Image")));
            this.ribbonButton32.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton32.LargeImage")));
            this.ribbonButton32.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton32.Name = "ribbonButton32";
            this.ribbonButton32.SmallImage = global::RibbonDemo.Properties.Resources.textalignleft16;
            this.ribbonButton32.Text = "ribbonButton32";
            // 
            // ribbonButton33
            // 
            this.ribbonButton33.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton33.Image")));
            this.ribbonButton33.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton33.LargeImage")));
            this.ribbonButton33.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton33.Name = "ribbonButton33";
            this.ribbonButton33.SmallImage = global::RibbonDemo.Properties.Resources.textaligncenter16;
            this.ribbonButton33.Text = "ribbonButton33";
            // 
            // ribbonButton34
            // 
            this.ribbonButton34.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton34.Image")));
            this.ribbonButton34.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton34.LargeImage")));
            this.ribbonButton34.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton34.Name = "ribbonButton34";
            this.ribbonButton34.SmallImage = global::RibbonDemo.Properties.Resources.textalignright16;
            this.ribbonButton34.Text = "ribbonButton34";
            // 
            // ribbonButton35
            // 
            this.ribbonButton35.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton35.Image")));
            this.ribbonButton35.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton35.LargeImage")));
            this.ribbonButton35.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton35.Name = "ribbonButton35";
            this.ribbonButton35.SmallImage = global::RibbonDemo.Properties.Resources.textalignjustify16;
            this.ribbonButton35.Text = "ribbonButton35";
            // 
            // ribbonPanel4
            // 
            this.ribbonPanel4.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonPanel4.Image")));
            this.ribbonPanel4.Items.Add(this.lst);
            this.ribbonPanel4.Items.Add(this.ribbonButton36);
            this.ribbonPanel4.Name = "ribbonPanel4";
            this.ribbonPanel4.Text = "Styles";
            // 
            // lst
            // 
            this.lst.ButtonsSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Large;
            this.lst.FlowToBottom = false;
            this.lst.ItemsSizeInDropwDownMode = new System.Drawing.Size(7, 5);
            this.lst.Name = "lst";
            this.lst.Text = "ribbonButtonList1";
            // 
            // ribbonButton36
            // 
            this.ribbonButton36.DropDownItems.Add(this.ribbonButton37);
            this.ribbonButton36.DropDownItems.Add(this.itemColors);
            this.ribbonButton36.DropDownItems.Add(this.ribbonButton39);
            this.ribbonButton36.DropDownItems.Add(this.ribbonSeparator1);
            this.ribbonButton36.DropDownItems.Add(this.ribbonButton40);
            this.ribbonButton36.Image = global::RibbonDemo.Properties.Resources.stylechange32;
            this.ribbonButton36.LargeImage = global::RibbonDemo.Properties.Resources.stylechange32;
            this.ribbonButton36.MinSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Large;
            this.ribbonButton36.Name = "ribbonButton36";
            this.ribbonButton36.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton36.SmallImage")));
            this.ribbonButton36.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.ribbonButton36.Text = "Change Styles";
            // 
            // ribbonButton37
            // 
            this.ribbonButton37.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton37.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton37.Image")));
            this.ribbonButton37.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton37.LargeImage")));
            this.ribbonButton37.Name = "ribbonButton37";
            this.ribbonButton37.SmallImage = global::RibbonDemo.Properties.Resources.styleset16;
            this.ribbonButton37.Text = "Style set";
            // 
            // itemColors
            // 
            this.itemColors.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.itemColors.DropDownItems.Add(this.ribbonButton38);
            this.itemColors.DropDownItems.Add(this.ribbonSeparator2);
            this.itemColors.DropDownItems.Add(this.ribbonButton41);
            this.itemColors.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("itemColors.Image")));
            this.itemColors.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("itemColors.LargeImage")));
            this.itemColors.Name = "itemColors";
            this.itemColors.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("itemColors.SmallImage")));
            this.itemColors.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.itemColors.Text = "Colors";
            // 
            // ribbonButton38
            // 
            this.ribbonButton38.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton38.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton38.Image")));
            this.ribbonButton38.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton38.LargeImage")));
            this.ribbonButton38.Name = "ribbonButton38";
            this.ribbonButton38.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton38.SmallImage")));
            this.ribbonButton38.Text = "Create new theme colors...";
            // 
            // ribbonSeparator2
            // 
            this.ribbonSeparator2.Name = "ribbonSeparator2";
            // 
            // ribbonButton41
            // 
            this.ribbonButton41.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton41.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton41.Image")));
            this.ribbonButton41.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton41.LargeImage")));
            this.ribbonButton41.Name = "ribbonButton41";
            this.ribbonButton41.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton41.SmallImage")));
            this.ribbonButton41.Text = "Some other option";
            // 
            // ribbonButton39
            // 
            this.ribbonButton39.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton39.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton39.Image")));
            this.ribbonButton39.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton39.LargeImage")));
            this.ribbonButton39.Name = "ribbonButton39";
            this.ribbonButton39.SmallImage = global::RibbonDemo.Properties.Resources.themefont;
            this.ribbonButton39.Text = "Fonts";
            // 
            // ribbonSeparator1
            // 
            this.ribbonSeparator1.Name = "ribbonSeparator1";
            // 
            // ribbonButton40
            // 
            this.ribbonButton40.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton40.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton40.Image")));
            this.ribbonButton40.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton40.LargeImage")));
            this.ribbonButton40.Name = "ribbonButton40";
            this.ribbonButton40.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton40.SmallImage")));
            this.ribbonButton40.Text = "Set as default value";
            // 
            // ribbonPanel5
            // 
            this.ribbonPanel5.Items.Add(this.ribbonButton46);
            this.ribbonPanel5.Items.Add(this.ribbonButton47);
            this.ribbonPanel5.Items.Add(this.ribbonButton48);
            this.ribbonPanel5.Items.Add(this.ribbonButton49);
            this.ribbonPanel5.Name = "ribbonPanel5";
            this.ribbonPanel5.Text = "Editing";
            // 
            // ribbonButton46
            // 
            this.ribbonButton46.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton46.Image")));
            this.ribbonButton46.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton46.LargeImage")));
            this.ribbonButton46.MinSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Large;
            this.ribbonButton46.Name = "ribbonButton46";
            this.ribbonButton46.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton46.SmallImage")));
            this.ribbonButton46.Text = "Find";
            this.ribbonButton46.ToolTip = "Find";
            // 
            // ribbonButton47
            // 
            this.ribbonButton47.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton47.Image")));
            this.ribbonButton47.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton47.LargeImage")));
            this.ribbonButton47.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton47.Name = "ribbonButton47";
            this.ribbonButton47.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton47.SmallImage")));
            this.ribbonButton47.Text = "Replace";
            // 
            // ribbonButton48
            // 
            this.ribbonButton48.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton48.Image")));
            this.ribbonButton48.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton48.LargeImage")));
            this.ribbonButton48.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton48.Name = "ribbonButton48";
            this.ribbonButton48.SmallImage = global::RibbonDemo.Properties.Resources.goto16;
            this.ribbonButton48.Text = "Go To";
            // 
            // ribbonButton49
            // 
            this.ribbonButton49.DropDownItems.Add(this.ribbonButton50);
            this.ribbonButton49.DropDownItems.Add(this.ribbonButton51);
            this.ribbonButton49.DropDownItems.Add(this.ribbonButton52);
            this.ribbonButton49.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton49.Image")));
            this.ribbonButton49.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton49.LargeImage")));
            this.ribbonButton49.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton49.Name = "ribbonButton49";
            this.ribbonButton49.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton49.SmallImage")));
            this.ribbonButton49.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.ribbonButton49.Text = "Select";
            // 
            // ribbonButton50
            // 
            this.ribbonButton50.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton50.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton50.Image")));
            this.ribbonButton50.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton50.LargeImage")));
            this.ribbonButton50.Name = "ribbonButton50";
            this.ribbonButton50.SmallImage = global::RibbonDemo.Properties.Resources.pageblank16;
            this.ribbonButton50.Text = "Select everything";
            // 
            // ribbonButton51
            // 
            this.ribbonButton51.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton51.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton51.Image")));
            this.ribbonButton51.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton51.LargeImage")));
            this.ribbonButton51.Name = "ribbonButton51";
            this.ribbonButton51.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton51.SmallImage")));
            this.ribbonButton51.Text = "Select Text";
            // 
            // ribbonButton52
            // 
            this.ribbonButton52.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton52.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton52.Image")));
            this.ribbonButton52.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton52.LargeImage")));
            this.ribbonButton52.Name = "ribbonButton52";
            this.ribbonButton52.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton52.SmallImage")));
            this.ribbonButton52.Text = "Select text with similar format";
            // 
            // ribbonTab2
            // 
            this.ribbonTab2.Name = "ribbonTab2";
            this.ribbonTab2.Panels.Add(this.ribbonPanel6);
            this.ribbonTab2.Panels.Add(this.ribbonPanel7);
            this.ribbonTab2.Panels.Add(this.ribbonPanel8);
            this.ribbonTab2.Text = "Insert";
            // 
            // ribbonPanel6
            // 
            this.ribbonPanel6.Name = "ribbonPanel6";
            this.ribbonPanel6.Text = "Pages";
            // 
            // ribbonPanel7
            // 
            this.ribbonPanel7.Name = "ribbonPanel7";
            this.ribbonPanel7.Text = "Tables";
            // 
            // ribbonPanel8
            // 
            this.ribbonPanel8.Name = "ribbonPanel8";
            this.ribbonPanel8.Text = "Illustrations";
            // 
            // ribbonTab3
            // 
            this.ribbonTab3.Name = "ribbonTab3";
            this.ribbonTab3.Panels.Add(this.ribbonPanel9);
            this.ribbonTab3.Panels.Add(this.ribbonPanel10);
            this.ribbonTab3.Text = "Page Layout";
            // 
            // ribbonPanel9
            // 
            this.ribbonPanel9.Name = "ribbonPanel9";
            this.ribbonPanel9.Text = "Themes";
            // 
            // ribbonPanel10
            // 
            this.ribbonPanel10.Name = "ribbonPanel10";
            this.ribbonPanel10.Text = "Page Setup";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Peru;
            this.panelMain.Controls.Add(this.label4);
            this.panelMain.Controls.Add(this.label3);
            this.panelMain.Controls.Add(this.label2);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 150);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(928, 114);
            this.panelMain.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = Majorsilence.Forms.DockStyle.Right;
            this.label4.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(824, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Dock - RIGHT";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = Majorsilence.Forms.DockStyle.Bottom;
            this.label3.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(94, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Dock - BOTTOM";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = Majorsilence.Forms.DockStyle.Left;
            this.label2.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Dock - LEFT";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = Majorsilence.Forms.DockStyle.Top;
            this.label1.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dock - TOP";
            // 
            // ribbonLabel1
            // 
            this.ribbonLabel1.Name = "ribbonLabel1";
            this.ribbonLabel1.Text = "Verdana";
            // 
            // ribbonLabel2
            // 
            this.ribbonLabel2.Name = "ribbonLabel2";
            this.ribbonLabel2.Text = "Arial";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 264);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.ribbon1);
            this.KeyPreview = true;
            this.Name = "MainForm";
            this.Text = "Ribbon Demo Form";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private RibbonTab ribbonTab1;
        private RibbonPanel ribbonPanel1;
        private RibbonButton ribbonButton1;
        protected Ribbon ribbon1;
        private RibbonButton ribbonButton2;
        private RibbonButton ribbonButton3;
        private RibbonButton ribbonButton4;
        private RibbonButton ribbonButton5;
        private RibbonButton ribbonButton6;
        private RibbonButton ribbonButton7;
        private RibbonPanel ribbonPanel2;
        private RibbonItemGroup ribbonItemGroup1;
        private RibbonComboBox ribbonComboBox1;
        private RibbonComboBox ribbonComboBox2;
        private RibbonItemGroup ribbonItemGroup2;
        private RibbonButton ribbonButton8;
        private RibbonButton ribbonButton9;
        private RibbonItemGroup ribbonItemGroup3;
        private RibbonButton ribbonButton10;
        private RibbonItemGroup ribbonItemGroup4;
        private RibbonButton ribbonButton11;
        private RibbonButton ribbonButton12;
        private RibbonButton ribbonButton13;
        private RibbonButton ribbonButton14;
        private RibbonButton ribbonButton15;
        private RibbonButton ribbonButton16;
        private RibbonButton ribbonButton17;
        private RibbonButton ribbonButton18;
        private RibbonButton ribbonButton19;
        private RibbonButton ribbonButton20;
        private RibbonButton ribbonButton21;
        private RibbonButton ribbonButton22;
        private RibbonPanel ribbonPanel3;
        private RibbonItemGroup ribbonItemGroup5;
        private RibbonColorChooser ribbonColorChooser1;
        private RibbonColorChooser ribbonColorChooser2;
        private RibbonItemGroup ribbonItemGroup6;
        private RibbonButton ribbonButton23;
        private RibbonButton ribbonButton24;
        private RibbonButton ribbonButton25;
        private RibbonItemGroup ribbonItemGroup7;
        private RibbonItemGroup ribbonItemGroup8;
        private RibbonItemGroup ribbonItemGroup9;
        private RibbonItemGroup ribbonItemGroup10;
        private RibbonItemGroup ribbonItemGroup11;
        private RibbonButton ribbonButton26;
        private RibbonButton ribbonButton27;
        private RibbonButton ribbonButton28;
        private RibbonButton ribbonButton29;
        private RibbonButton ribbonButton30;
        private RibbonColorChooser ribbonColorChooser3;
        private RibbonButton ribbonButton31;
        private RibbonItemGroup ribbonItemGroup12;
        private RibbonButton ribbonButton32;
        private RibbonButton ribbonButton33;
        private RibbonButton ribbonButton34;
        private RibbonButton ribbonButton35;
        private RibbonPanel ribbonPanel4;
        private RibbonButtonList lst;
        private RibbonButton ribbonButton36;
        private RibbonButton ribbonButton37;
        private RibbonButton itemColors;
        private RibbonButton ribbonButton39;
        private RibbonSeparator ribbonSeparator1;
        private RibbonButton ribbonButton40;
        private RibbonButton ribbonButton38;
        private RibbonSeparator ribbonSeparator2;
        private RibbonButton ribbonButton41;
        private RibbonButton ribbonButton42;
        private RibbonButton ribbonButton43;
        private RibbonButton ribbonButton44;
        private RibbonButton ribbonButton45;
        private RibbonOrbMenuItem ribbonOrbMenuItem1;
        private RibbonOrbMenuItem ribbonOrbMenuItem2;
        private RibbonOrbMenuItem ribbonOrbMenuItem3;
        private RibbonOrbMenuItem ribbonOrbMenuItem4;
        private RibbonSeparator ribbonSeparator3;
        private RibbonOrbMenuItem ribbonOrbMenuItem5;
        private RibbonOrbMenuItem ribbonOrbMenuItem6;
        private RibbonOrbMenuItem ribbonOrbMenuItem7;
        private RibbonOrbMenuItem ribbonOrbMenuItem8;
        private RibbonSeparator ribbonSeparator4;
        private RibbonOrbMenuItem ribbonOrbMenuItem9;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem1;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem2;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem3;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem4;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem5;
        private RibbonSeparator ribbonSeparator5;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem6;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem7;
        private RibbonDescriptionMenuItem ribbonDescriptionMenuItem8;
        private RibbonSeparator ribbonSeparator6;
        private RibbonOrbOptionButton ribbonOrbOptionButton1;
        private RibbonOrbOptionButton ribbonOrbOptionButton2;
        private RibbonOrbRecentItem ribbonOrbRecentItem1;
        private RibbonOrbRecentItem ribbonOrbRecentItem2;
        private RibbonOrbRecentItem ribbonOrbRecentItem3;
        private RibbonPanel ribbonPanel5;
        private RibbonButton ribbonButton46;
        private RibbonButton ribbonButton47;
        private RibbonButton ribbonButton48;
        private RibbonButton ribbonButton49;
        private RibbonButton ribbonButton50;
        private RibbonButton ribbonButton51;
        private RibbonButton ribbonButton52;
        private RibbonSeparator ribbonSeparator7;
        private Panel panelMain;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private RibbonButton dropDownButtonSave;
        private RibbonButton dropDownButtonPrint;
        private RibbonButton dropDownButtonUndo;
        private RibbonButton dropDownButtonOpen;
        private RibbonTab ribbonTab2;
        private RibbonPanel ribbonPanel6;
        private RibbonPanel ribbonPanel7;
        private RibbonPanel ribbonPanel8;
        private RibbonTab ribbonTab3;
        private RibbonPanel ribbonPanel9;
        private RibbonPanel ribbonPanel10;
        private RibbonLabel ribbonLabel1;
        private RibbonLabel ribbonLabel2;
    }
}