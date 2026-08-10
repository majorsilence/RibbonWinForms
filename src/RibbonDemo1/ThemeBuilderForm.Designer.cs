using System.ComponentModel;
using Majorsilence.Forms.Ribbons;
using Ribbon = Majorsilence.Forms.Ribbons.Ribbon;
using RibbonItemGroup = Majorsilence.Forms.Ribbons.RibbonItemGroup;
using Theme = Majorsilence.Forms.Ribbons.Theme;
using Majorsilence.Forms;

namespace RibbonDemo
{
    partial class ThemeBuilderForm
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
            Majorsilence.Forms.ComponentResourceManager resources = new Majorsilence.Forms.ComponentResourceManager(typeof(ThemeBuilderForm));
            this.flowLayoutPanel1 = new Majorsilence.Forms.FlowLayoutPanel();
            this.tableLayoutPanel1 = new Majorsilence.Forms.TableLayoutPanel();
            this.c1 = new Majorsilence.Forms.Label();
            this.c2 = new Majorsilence.Forms.Label();
            this.c3 = new Majorsilence.Forms.Label();
            this.c4 = new Majorsilence.Forms.Label();
            this.c5 = new Majorsilence.Forms.Label();
            this.c6 = new Majorsilence.Forms.Label();
            this.panel1 = new Majorsilence.Forms.Panel();
            this.txtThemeFile = new Majorsilence.Forms.TextBox();
            this.groupBox1 = new Majorsilence.Forms.GroupBox();
            this.label5 = new Majorsilence.Forms.Label();
            this.cboOfficeStyle = new Majorsilence.Forms.ComboBox();
            this.lblLoadTheme = new Majorsilence.Forms.Label();
            this.cboChooseTheme = new Majorsilence.Forms.ComboBox();
            this.btThemeSaveXML = new Majorsilence.Forms.Button();
            this.btThemeSaveIni = new Majorsilence.Forms.Button();
            this.label10 = new Majorsilence.Forms.Label();
            this.label9 = new Majorsilence.Forms.Label();
            this.label4 = new Majorsilence.Forms.Label();
            this.txtDateCreated = new Majorsilence.Forms.TextBox();
            this.txtAuthorWebsite = new Majorsilence.Forms.TextBox();
            this.txtAuthorEmail = new Majorsilence.Forms.TextBox();
            this.txtAuthor = new Majorsilence.Forms.TextBox();
            this.txtThemeName = new Majorsilence.Forms.TextBox();
            this.label3 = new Majorsilence.Forms.Label();
            this.label2 = new Majorsilence.Forms.Label();
            this.btLoadFile = new Majorsilence.Forms.Button();
            this.textBox1 = new Majorsilence.Forms.TextBox();
            this.label1 = new Majorsilence.Forms.Label();
            this.btGenerateThemeClass = new Majorsilence.Forms.Button();
            this.splitContainer1 = new Majorsilence.Forms.SplitContainer();
            this.naviMain1 = new RibbonDemo.NaviMain();
            this.tableLayoutPanel2 = new Majorsilence.Forms.TableLayoutPanel();
            this.ribbon1 = new Majorsilence.Forms.Ribbons.Ribbon();
            this.ribbonContext1 = new Majorsilence.Forms.Ribbons.RibbonContext();
            this.ribbonOrbMenuItem1 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbMenuItem2 = new Majorsilence.Forms.Ribbons.RibbonOrbMenuItem();
            this.ribbonOrbOptionButton1 = new Majorsilence.Forms.Ribbons.RibbonOrbOptionButton();
            this.ribbonOrbRecentItem1 = new Majorsilence.Forms.Ribbons.RibbonOrbRecentItem();
            this.ribbonOrbRecentItem2 = new Majorsilence.Forms.Ribbons.RibbonOrbRecentItem();
            this.DummyAppButton = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonSeparator2 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonButton2 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonTab1 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel1 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton3 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton28 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton31 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton32 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton7 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton1 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton24 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton25 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton26 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton5 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel4 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonComboBox2 = new Majorsilence.Forms.Ribbons.RibbonComboBox();
            this.ribbonButton6 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton21 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton22 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton23 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonComboBox3 = new Majorsilence.Forms.Ribbons.RibbonComboBox();
            this.ribbonButton29 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton30 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonItemGroup2 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton8 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton9 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton10 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton16 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton17 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton11 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton12 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton13 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonSeparator3 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonItemGroup3 = new Majorsilence.Forms.Ribbons.RibbonItemGroup();
            this.ribbonButton15 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton18 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton14 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton19 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton20 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel2 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonCheckBox1 = new Majorsilence.Forms.Ribbons.RibbonCheckBox();
            this.ribbonUpDown1 = new Majorsilence.Forms.Ribbons.RibbonUpDown();
            this.ribbonTextBox1 = new Majorsilence.Forms.Ribbons.RibbonTextBox();
            this.ribbonSeparator1 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.ribbonButtonList1 = new Majorsilence.Forms.Ribbons.RibbonButtonList();
            this.ribbonButton4 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel3 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonHost1 = new Majorsilence.Forms.Ribbons.RibbonHost();
            this.ribbonTab2 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel13 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton37 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.FontEnableDisableHomeButton = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonTab5 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel7 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton35 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton36 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel8 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonCheckBox2 = new Majorsilence.Forms.Ribbons.RibbonCheckBox();
            this.ribbonTab3 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel9 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonUpDown2 = new Majorsilence.Forms.Ribbons.RibbonUpDown();
            this.ribbonTab6 = new Majorsilence.Forms.Ribbons.RibbonTab();
            this.ribbonPanel10 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonPanel11 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonPanel12 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonTextBox2 = new Majorsilence.Forms.Ribbons.RibbonTextBox();
            this.ribbonPanel5 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton27 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonPanel6 = new Majorsilence.Forms.Ribbons.RibbonPanel();
            this.ribbonButton33 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonButton34 = new Majorsilence.Forms.Ribbons.RibbonButton();
            this.ribbonSeparator4 = new Majorsilence.Forms.Ribbons.RibbonSeparator();
            this.flowLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();       // 17/08/19: tajbender: Comment out cause this will crash
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Controls.Add(this.tableLayoutPanel1);
            this.flowLayoutPanel1.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 202);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(658, 278);
            this.flowLayoutPanel1.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoScroll = true;
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.c1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.c2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.c3, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.c4, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.c5, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.c6, 1, 0);
            this.tableLayoutPanel1.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(425, 33);
            this.tableLayoutPanel1.TabIndex = 11;
            // 
            // c1
            // 
            this.c1.AutoSize = true;
            this.c1.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Underline, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c1.Location = new System.Drawing.Point(3, 0);
            this.c1.Name = "c1";
            this.c1.Padding = new Majorsilence.Forms.Padding(0, 10, 0, 10);
            this.c1.Size = new System.Drawing.Size(84, 33);
            this.c1.TabIndex = 4;
            this.c1.Text = "RibbonColorPart";
            // 
            // c2
            // 
            this.c2.AutoSize = true;
            this.c2.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Underline, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c2.Location = new System.Drawing.Point(171, 0);
            this.c2.Name = "c2";
            this.c2.Padding = new Majorsilence.Forms.Padding(0, 10, 0, 10);
            this.c2.Size = new System.Drawing.Size(31, 33);
            this.c2.TabIndex = 5;
            this.c2.Text = "Color";
            // 
            // c3
            // 
            this.c3.AutoSize = true;
            this.c3.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Underline, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c3.Location = new System.Drawing.Point(208, 0);
            this.c3.Name = "c3";
            this.c3.Padding = new Majorsilence.Forms.Padding(0, 10, 0, 10);
            this.c3.Size = new System.Drawing.Size(77, 33);
            this.c3.TabIndex = 6;
            this.c3.Text = "HexColorString";
            // 
            // c4
            // 
            this.c4.AutoSize = true;
            this.c4.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Underline, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c4.Location = new System.Drawing.Point(291, 0);
            this.c4.Name = "c4";
            this.c4.Padding = new Majorsilence.Forms.Padding(0, 10, 0, 10);
            this.c4.Size = new System.Drawing.Size(64, 33);
            this.c4.TabIndex = 7;
            this.c4.Text = "Select Color";
            // 
            // c5
            // 
            this.c5.AutoSize = true;
            this.c5.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Underline, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c5.Location = new System.Drawing.Point(361, 0);
            this.c5.Name = "c5";
            this.c5.Padding = new Majorsilence.Forms.Padding(0, 10, 0, 10);
            this.c5.Size = new System.Drawing.Size(61, 33);
            this.c5.TabIndex = 8;
            this.c5.Text = "Invert Color";
            // 
            // c6
            // 
            this.c6.AutoSize = true;
            this.c6.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 8.25F, Majorsilence.Forms.Drawing.FontStyle.Underline, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c6.Location = new System.Drawing.Point(93, 0);
            this.c6.Name = "c6";
            this.c6.Padding = new Majorsilence.Forms.Padding(0, 10, 0, 10);
            this.c6.Size = new System.Drawing.Size(72, 33);
            this.c6.TabIndex = 9;
            this.c6.Text = "Transparency";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtThemeFile);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btLoadFile);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btGenerateThemeClass);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(649, 193);
            this.panel1.TabIndex = 3;
            // 
            // txtThemeFile
            // 
            this.txtThemeFile.Location = new System.Drawing.Point(253, 34);
            this.txtThemeFile.Name = "txtThemeFile";
            this.txtThemeFile.Size = new System.Drawing.Size(393, 20);
            this.txtThemeFile.TabIndex = 13;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cboOfficeStyle);
            this.groupBox1.Controls.Add(this.lblLoadTheme);
            this.groupBox1.Controls.Add(this.cboChooseTheme);
            this.groupBox1.Controls.Add(this.btThemeSaveXML);
            this.groupBox1.Controls.Add(this.btThemeSaveIni);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtDateCreated);
            this.groupBox1.Controls.Add(this.txtAuthorWebsite);
            this.groupBox1.Controls.Add(this.txtAuthorEmail);
            this.groupBox1.Controls.Add(this.txtAuthor);
            this.groupBox1.Controls.Add(this.txtThemeName);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(3, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(643, 127);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Theme File";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(536, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Select a Style";
            // 
            // cboOfficeStyle
            // 
            this.cboOfficeStyle.DropDownStyle = Majorsilence.Forms.ComboBoxStyle.DropDownList;
            this.cboOfficeStyle.FormattingEnabled = true;
            this.cboOfficeStyle.Items.AddRange(new object[] {
            "Office 2007",
            "Office 2010",
            "Office 2013"});
            this.cboOfficeStyle.Location = new System.Drawing.Point(539, 56);
            this.cboOfficeStyle.Name = "cboOfficeStyle";
            this.cboOfficeStyle.Size = new System.Drawing.Size(98, 21);
            this.cboOfficeStyle.TabIndex = 15;
            this.cboOfficeStyle.SelectedIndexChanged += new System.EventHandler(this.cboOfficeStyle_SelectedIndexChanged);
            // 
            // lblLoadTheme
            // 
            this.lblLoadTheme.AutoSize = true;
            this.lblLoadTheme.Location = new System.Drawing.Point(536, 80);
            this.lblLoadTheme.Name = "lblLoadTheme";
            this.lblLoadTheme.Size = new System.Drawing.Size(82, 13);
            this.lblLoadTheme.TabIndex = 14;
            this.lblLoadTheme.Text = "Select a Theme";
            // 
            // cboChooseTheme
            // 
            this.cboChooseTheme.FormattingEnabled = true;
            this.cboChooseTheme.Items.AddRange(new object[] {
            "Normal",
            "Blue",
            "Blue_2010",
            "Black",
            "Green",
            "Purple",
            "JellyBelly",
            "Halloween"});
            this.cboChooseTheme.Location = new System.Drawing.Point(539, 96);
            this.cboChooseTheme.Name = "cboChooseTheme";
            this.cboChooseTheme.Size = new System.Drawing.Size(98, 21);
            this.cboChooseTheme.TabIndex = 13;
            this.cboChooseTheme.Text = "Normal";
            this.cboChooseTheme.SelectedIndexChanged += new System.EventHandler(this.cboChooseTheme_SelectedIndexChanged);
            // 
            // btThemeSaveXML
            // 
            this.btThemeSaveXML.Location = new System.Drawing.Point(265, 96);
            this.btThemeSaveXML.Name = "btThemeSaveXML";
            this.btThemeSaveXML.Size = new System.Drawing.Size(244, 23);
            this.btThemeSaveXML.TabIndex = 12;
            this.btThemeSaveXML.Text = "Save Theme as XML File";
            this.btThemeSaveXML.UseVisualStyleBackColor = true;
            this.btThemeSaveXML.Click += new System.EventHandler(this.btThemeSaveXML_Click);
            // 
            // btThemeSaveIni
            // 
            this.btThemeSaveIni.Location = new System.Drawing.Point(15, 96);
            this.btThemeSaveIni.Name = "btThemeSaveIni";
            this.btThemeSaveIni.Size = new System.Drawing.Size(244, 23);
            this.btThemeSaveIni.TabIndex = 11;
            this.btThemeSaveIni.Text = "Save Theme as INI File";
            this.btThemeSaveIni.UseVisualStyleBackColor = true;
            this.btThemeSaveIni.Click += new System.EventHandler(this.btThemeSaveIni_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(284, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 13);
            this.label10.TabIndex = 10;
            this.label10.Text = "Date Created:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(284, 21);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "Author Website";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Author Email:";
            // 
            // txtDateCreated
            // 
            this.txtDateCreated.Location = new System.Drawing.Point(376, 44);
            this.txtDateCreated.Name = "txtDateCreated";
            this.txtDateCreated.Size = new System.Drawing.Size(150, 20);
            this.txtDateCreated.TabIndex = 6;
            // 
            // txtAuthorWebsite
            // 
            this.txtAuthorWebsite.Location = new System.Drawing.Point(376, 18);
            this.txtAuthorWebsite.Name = "txtAuthorWebsite";
            this.txtAuthorWebsite.Size = new System.Drawing.Size(150, 20);
            this.txtAuthorWebsite.TabIndex = 5;
            // 
            // txtAuthorEmail
            // 
            this.txtAuthorEmail.Location = new System.Drawing.Point(92, 70);
            this.txtAuthorEmail.Name = "txtAuthorEmail";
            this.txtAuthorEmail.Size = new System.Drawing.Size(150, 20);
            this.txtAuthorEmail.TabIndex = 4;
            // 
            // txtAuthor
            // 
            this.txtAuthor.Location = new System.Drawing.Point(92, 44);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(150, 20);
            this.txtAuthor.TabIndex = 3;
            // 
            // txtThemeName
            // 
            this.txtThemeName.Location = new System.Drawing.Point(92, 18);
            this.txtThemeName.Name = "txtThemeName";
            this.txtThemeName.Size = new System.Drawing.Size(150, 20);
            this.txtThemeName.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Author:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Theme Name:";
            // 
            // btLoadFile
            // 
            this.btLoadFile.Location = new System.Drawing.Point(3, 32);
            this.btLoadFile.Name = "btLoadFile";
            this.btLoadFile.Size = new System.Drawing.Size(244, 23);
            this.btLoadFile.TabIndex = 12;
            this.btLoadFile.Text = "Load Theme File";
            this.btLoadFile.UseVisualStyleBackColor = true;
            this.btLoadFile.Click += new System.EventHandler(this.btLoadFile_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(244, 5);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(137, 20);
            this.textBox1.TabIndex = 10;
            this.textBox1.DoubleClick += new System.EventHandler(this.textBox1_DoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(175, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Class Name";
            // 
            // btGenerateThemeClass
            // 
            this.btGenerateThemeClass.Location = new System.Drawing.Point(3, 3);
            this.btGenerateThemeClass.Name = "btGenerateThemeClass";
            this.btGenerateThemeClass.Size = new System.Drawing.Size(166, 23);
            this.btGenerateThemeClass.TabIndex = 8;
            this.btGenerateThemeClass.Text = "Generate ColorTable Class";
            this.btGenerateThemeClass.UseVisualStyleBackColor = true;
            this.btGenerateThemeClass.Click += new System.EventHandler(this.btGenerateThemeClass_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 138);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.naviMain1);
            this.splitContainer1.Panel1.RightToLeft = Majorsilence.Forms.RightToLeft.No;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer1.Panel2.RightToLeft = Majorsilence.Forms.RightToLeft.No;
            this.splitContainer1.Size = new System.Drawing.Size(897, 483);
            this.splitContainer1.SplitterDistance = 229;
            this.splitContainer1.TabIndex = 4;
            // 
            // naviMain1
            // 
            this.naviMain1.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.naviMain1.Location = new System.Drawing.Point(0, 0);
            this.naviMain1.Name = "naviMain1";
            this.naviMain1.Size = new System.Drawing.Size(229, 483);
            this.naviMain1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new Majorsilence.Forms.ColumnStyle(Majorsilence.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.flowLayoutPanel1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel2.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new Majorsilence.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new Majorsilence.Forms.RowStyle(Majorsilence.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(664, 483);
            this.tableLayoutPanel2.TabIndex = 13;
            // 
            // ribbon1
            // 
            this.ribbon1.Contexts.Add(this.ribbonContext1);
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
            this.ribbon1.OrbDropDown.Name = "";
            this.ribbon1.OrbDropDown.OptionItems.Add(this.ribbonOrbOptionButton1);
            this.ribbon1.OrbDropDown.RecentItems.Add(this.ribbonOrbRecentItem1);
            this.ribbon1.OrbDropDown.RecentItems.Add(this.ribbonOrbRecentItem2);
            this.ribbon1.OrbDropDown.Size = new System.Drawing.Size(527, 160);
            this.ribbon1.OrbDropDown.TabIndex = 0;
            this.ribbon1.OrbStyle = Majorsilence.Forms.Ribbons.RibbonOrbStyle.Office_2010;
            this.ribbon1.OrbText = "File";
            // 
            // 
            // 
            this.ribbon1.QuickAccessToolbar.Items.Add(this.DummyAppButton);
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonSeparator2);
            this.ribbon1.QuickAccessToolbar.Items.Add(this.ribbonButton2);
            this.ribbon1.RibbonTabFont = new Majorsilence.Forms.Drawing.Font("Segoe UI", 9F, Majorsilence.Forms.Drawing.FontStyle.Regular, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ribbon1.Size = new System.Drawing.Size(897, 138);
            this.ribbon1.TabIndex = 0;
            this.ribbon1.Tabs.Add(this.ribbonTab1);
            this.ribbon1.Tabs.Add(this.ribbonTab2);
            this.ribbon1.Tabs.Add(this.ribbonTab5);
            this.ribbon1.Tabs.Add(this.ribbonTab3);
            this.ribbon1.Tabs.Add(this.ribbonTab6);
            this.ribbon1.TabsMargin = new Majorsilence.Forms.Padding(6, 26, 20, 0);
            this.ribbon1.TabSpacing = 3;
            this.ribbon1.ThemeColor = Majorsilence.Forms.Ribbons.RibbonTheme.Blue_2010;
            this.ribbon1.UseAlwaysStandardTheme = true;
            // 
            // ribbonContext1
            // 
            this.ribbonContext1.GlowColor = System.Drawing.Color.Black;
            this.ribbonContext1.Text = "ribbonContext1";
            this.ribbonContext1.Visible = true;
            // 
            // ribbonOrbMenuItem1
            // 
            this.ribbonOrbMenuItem1.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem1.Enabled = false;
            this.ribbonOrbMenuItem1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.Image")));
            this.ribbonOrbMenuItem1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.LargeImage")));
            this.ribbonOrbMenuItem1.Name = "ribbonOrbMenuItem1";
            this.ribbonOrbMenuItem1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem1.SmallImage")));
            this.ribbonOrbMenuItem1.Text = "ribbonOrbMenuItem1";
            // 
            // ribbonOrbMenuItem2
            // 
            this.ribbonOrbMenuItem2.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonOrbMenuItem2.Enabled = false;
            this.ribbonOrbMenuItem2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem2.Image")));
            this.ribbonOrbMenuItem2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem2.LargeImage")));
            this.ribbonOrbMenuItem2.Name = "ribbonOrbMenuItem2";
            this.ribbonOrbMenuItem2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbMenuItem2.SmallImage")));
            this.ribbonOrbMenuItem2.Text = "ribbonOrbMenuItem2";
            // 
            // ribbonOrbOptionButton1
            // 
            this.ribbonOrbOptionButton1.Enabled = false;
            this.ribbonOrbOptionButton1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton1.Image")));
            this.ribbonOrbOptionButton1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton1.LargeImage")));
            this.ribbonOrbOptionButton1.Name = "ribbonOrbOptionButton1";
            this.ribbonOrbOptionButton1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbOptionButton1.SmallImage")));
            this.ribbonOrbOptionButton1.Text = "ribbonOrbOptionButton1";
            // 
            // ribbonOrbRecentItem1
            // 
            this.ribbonOrbRecentItem1.Enabled = false;
            this.ribbonOrbRecentItem1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem1.Image")));
            this.ribbonOrbRecentItem1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem1.LargeImage")));
            this.ribbonOrbRecentItem1.Name = "ribbonOrbRecentItem1";
            this.ribbonOrbRecentItem1.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem1.SmallImage")));
            this.ribbonOrbRecentItem1.Text = "ribbonOrbRecentItem1";
            // 
            // ribbonOrbRecentItem2
            // 
            this.ribbonOrbRecentItem2.Enabled = false;
            this.ribbonOrbRecentItem2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem2.Image")));
            this.ribbonOrbRecentItem2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem2.LargeImage")));
            this.ribbonOrbRecentItem2.Name = "ribbonOrbRecentItem2";
            this.ribbonOrbRecentItem2.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonOrbRecentItem2.SmallImage")));
            this.ribbonOrbRecentItem2.Text = "ribbonOrbRecentItem2";
            // 
            // DummyAppButton
            // 
            this.DummyAppButton.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("DummyAppButton.Image")));
            this.DummyAppButton.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("DummyAppButton.LargeImage")));
            this.DummyAppButton.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.DummyAppButton.Name = "DummyAppButton";
            this.DummyAppButton.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("DummyAppButton.SmallImage")));
            this.DummyAppButton.Text = "ribbonButton1";
            this.DummyAppButton.DoubleClick += new System.EventHandler(this.DummyAppButton_DoubleClick);
            this.DummyAppButton.Click += new System.EventHandler(this.DummyAppButton_Click);
            // 
            // ribbonSeparator2
            // 
            this.ribbonSeparator2.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonSeparator2.Name = "ribbonSeparator2";
            // 
            // ribbonButton2
            // 
            this.ribbonButton2.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.Image")));
            this.ribbonButton2.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton2.LargeImage")));
            this.ribbonButton2.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton2.Name = "ribbonButton2";
            this.ribbonButton2.SmallImage = global::RibbonDemo.Properties.Resources.casing16;
            this.ribbonButton2.Text = "ribbonButton2";
            this.ribbonButton2.ToolTip = "Font  changer";
            this.ribbonButton2.ToolTipTitle = "Font";
            // 
            // ribbonTab1
            // 
            this.ribbonTab1.Name = "ribbonTab1";
            this.ribbonTab1.Panels.Add(this.ribbonPanel1);
            this.ribbonTab1.Panels.Add(this.ribbonPanel4);
            this.ribbonTab1.Panels.Add(this.ribbonPanel2);
            this.ribbonTab1.Panels.Add(this.ribbonPanel3);
            this.ribbonTab1.Text = "Home";
            // 
            // ribbonPanel1
            // 
            this.ribbonPanel1.Items.Add(this.ribbonButton3);
            this.ribbonPanel1.Items.Add(this.ribbonButton7);
            this.ribbonPanel1.Items.Add(this.ribbonButton1);
            this.ribbonPanel1.Items.Add(this.ribbonButton5);
            this.ribbonPanel1.Name = "ribbonPanel1";
            this.ribbonPanel1.Text = "Clipboard";
            // 
            // ribbonButton3
            // 
            this.ribbonButton3.DropDownItems.Add(this.ribbonButton28);
            this.ribbonButton3.DropDownItems.Add(this.ribbonButton31);
            this.ribbonButton3.DropDownItems.Add(this.ribbonButton32);
            this.ribbonButton3.Image = global::RibbonDemo.Properties.Resources.paste32;
            this.ribbonButton3.LargeImage = global::RibbonDemo.Properties.Resources.paste32;
            this.ribbonButton3.MinSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Large;
            this.ribbonButton3.Name = "ribbonButton3";
            this.ribbonButton3.SmallImage = global::RibbonDemo.Properties.Resources.paste16;
            this.ribbonButton3.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton3.Text = "Paste";
            // 
            // ribbonButton28
            // 
            this.ribbonButton28.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton28.Enabled = false;
            this.ribbonButton28.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton28.Image")));
            this.ribbonButton28.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton28.LargeImage")));
            this.ribbonButton28.Name = "ribbonButton28";
            this.ribbonButton28.SmallImage = global::RibbonDemo.Properties.Resources.paste16;
            this.ribbonButton28.Text = "Paste";
            // 
            // ribbonButton31
            // 
            this.ribbonButton31.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton31.Enabled = false;
            this.ribbonButton31.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton31.Image")));
            this.ribbonButton31.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton31.LargeImage")));
            this.ribbonButton31.Name = "ribbonButton31";
            this.ribbonButton31.SmallImage = global::RibbonDemo.Properties.Resources.pastespecial16;
            this.ribbonButton31.Text = "Paste Special...";
            // 
            // ribbonButton32
            // 
            this.ribbonButton32.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton32.Enabled = false;
            this.ribbonButton32.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton32.Image")));
            this.ribbonButton32.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton32.LargeImage")));
            this.ribbonButton32.Name = "ribbonButton32";
            this.ribbonButton32.SmallImage = global::RibbonDemo.Properties.Resources.pastelink16;
            this.ribbonButton32.Text = "Paste as Hyperlink";
            // 
            // ribbonButton7
            // 
            this.ribbonButton7.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton7.Image")));
            this.ribbonButton7.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton7.LargeImage")));
            this.ribbonButton7.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton7.Name = "ribbonButton7";
            this.ribbonButton7.SmallImage = global::RibbonDemo.Properties.Resources.cut16;
            this.ribbonButton7.Text = "Cut";
            this.ribbonButton7.ToolTip = "Cuts the selection";
            this.ribbonButton7.ToolTipTitle = "Cut";
            // 
            // ribbonButton1
            // 
            this.ribbonButton1.DropDownItems.Add(this.ribbonButton24);
            this.ribbonButton1.DropDownItems.Add(this.ribbonButton25);
            this.ribbonButton1.DropDownItems.Add(this.ribbonButton26);
            this.ribbonButton1.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.Image")));
            this.ribbonButton1.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton1.LargeImage")));
            this.ribbonButton1.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton1.Name = "ribbonButton1";
            this.ribbonButton1.SmallImage = global::RibbonDemo.Properties.Resources.copy16;
            this.ribbonButton1.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton1.Text = "Copy";
            // 
            // ribbonButton24
            // 
            this.ribbonButton24.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton24.Enabled = false;
            this.ribbonButton24.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton24.Image")));
            this.ribbonButton24.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton24.LargeImage")));
            this.ribbonButton24.Name = "ribbonButton24";
            this.ribbonButton24.SmallImage = global::RibbonDemo.Properties.Resources.copy16;
            this.ribbonButton24.Text = "Copy";
            // 
            // ribbonButton25
            // 
            this.ribbonButton25.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton25.Enabled = false;
            this.ribbonButton25.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton25.Image")));
            this.ribbonButton25.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton25.LargeImage")));
            this.ribbonButton25.Name = "ribbonButton25";
            this.ribbonButton25.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton25.SmallImage")));
            this.ribbonButton25.Text = "Copy as Picture...";
            // 
            // ribbonButton26
            // 
            this.ribbonButton26.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton26.Enabled = false;
            this.ribbonButton26.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton26.Image")));
            this.ribbonButton26.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton26.LargeImage")));
            this.ribbonButton26.Name = "ribbonButton26";
            this.ribbonButton26.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton26.SmallImage")));
            this.ribbonButton26.Text = "This is a test of the popup length.";
            // 
            // ribbonButton5
            // 
            this.ribbonButton5.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton5.Image")));
            this.ribbonButton5.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton5.LargeImage")));
            this.ribbonButton5.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Medium;
            this.ribbonButton5.Name = "ribbonButton5";
            this.ribbonButton5.SmallImage = global::RibbonDemo.Properties.Resources.copyformat16;
            this.ribbonButton5.Text = "Format Painter";
            // 
            // ribbonPanel4
            // 
            this.ribbonPanel4.Items.Add(this.ribbonComboBox2);
            this.ribbonPanel4.Items.Add(this.ribbonComboBox3);
            this.ribbonPanel4.Items.Add(this.ribbonItemGroup2);
            this.ribbonPanel4.Items.Add(this.ribbonSeparator3);
            this.ribbonPanel4.Items.Add(this.ribbonItemGroup3);
            this.ribbonPanel4.Items.Add(this.ribbonButton14);
            this.ribbonPanel4.Name = "ribbonPanel4";
            this.ribbonPanel4.Tag = "";
            this.ribbonPanel4.Text = "Font";
            // 
            // ribbonComboBox2
            // 
            this.ribbonComboBox2.DropDownItems.Add(this.ribbonButton6);
            this.ribbonComboBox2.DropDownItems.Add(this.ribbonButton21);
            this.ribbonComboBox2.DropDownItems.Add(this.ribbonButton22);
            this.ribbonComboBox2.DropDownItems.Add(this.ribbonButton23);
            this.ribbonComboBox2.Name = "ribbonComboBox2";
            this.ribbonComboBox2.Text = "";
            this.ribbonComboBox2.TextBoxText = "Calibri";
            this.ribbonComboBox2.TextBoxWidth = 120;
            // 
            // ribbonButton6
            // 
            this.ribbonButton6.Enabled = false;
            this.ribbonButton6.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.Image")));
            this.ribbonButton6.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.LargeImage")));
            this.ribbonButton6.Name = "ribbonButton6";
            this.ribbonButton6.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton6.SmallImage")));
            this.ribbonButton6.Text = "Times New Roman";
            this.ribbonButton6.Value = "";
            // 
            // ribbonButton21
            // 
            this.ribbonButton21.Enabled = false;
            this.ribbonButton21.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton21.Image")));
            this.ribbonButton21.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton21.LargeImage")));
            this.ribbonButton21.Name = "ribbonButton21";
            this.ribbonButton21.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton21.SmallImage")));
            this.ribbonButton21.Text = "Consolas";
            this.ribbonButton21.Value = "";
            // 
            // ribbonButton22
            // 
            this.ribbonButton22.Enabled = false;
            this.ribbonButton22.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton22.Image")));
            this.ribbonButton22.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton22.LargeImage")));
            this.ribbonButton22.Name = "ribbonButton22";
            this.ribbonButton22.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton22.SmallImage")));
            this.ribbonButton22.Text = "Calibri";
            this.ribbonButton22.Value = "";
            // 
            // ribbonButton23
            // 
            this.ribbonButton23.Enabled = false;
            this.ribbonButton23.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton23.Image")));
            this.ribbonButton23.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton23.LargeImage")));
            this.ribbonButton23.Name = "ribbonButton23";
            this.ribbonButton23.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton23.SmallImage")));
            this.ribbonButton23.Text = "Courier New";
            this.ribbonButton23.Value = "";
            // 
            // ribbonComboBox3
            // 
            this.ribbonComboBox3.DropDownItems.Add(this.ribbonButton29);
            this.ribbonComboBox3.DropDownItems.Add(this.ribbonButton30);
            this.ribbonComboBox3.Name = "ribbonComboBox3";
            this.ribbonComboBox3.Text = "";
            this.ribbonComboBox3.TextBoxText = "11";
            this.ribbonComboBox3.TextBoxWidth = 40;
            // 
            // ribbonButton29
            // 
            this.ribbonButton29.Enabled = false;
            this.ribbonButton29.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton29.Image")));
            this.ribbonButton29.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton29.LargeImage")));
            this.ribbonButton29.Name = "ribbonButton29";
            this.ribbonButton29.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton29.SmallImage")));
            this.ribbonButton29.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDownListItem;
            this.ribbonButton29.Text = "9";
            // 
            // ribbonButton30
            // 
            this.ribbonButton30.Enabled = false;
            this.ribbonButton30.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton30.Image")));
            this.ribbonButton30.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton30.LargeImage")));
            this.ribbonButton30.Name = "ribbonButton30";
            this.ribbonButton30.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton30.SmallImage")));
            this.ribbonButton30.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDownListItem;
            this.ribbonButton30.Text = "10";
            // 
            // ribbonItemGroup2
            // 
            this.ribbonItemGroup2.Items.Add(this.ribbonButton8);
            this.ribbonItemGroup2.Items.Add(this.ribbonButton9);
            this.ribbonItemGroup2.Items.Add(this.ribbonButton10);
            this.ribbonItemGroup2.Items.Add(this.ribbonButton11);
            this.ribbonItemGroup2.Items.Add(this.ribbonButton12);
            this.ribbonItemGroup2.Items.Add(this.ribbonButton13);
            this.ribbonItemGroup2.Name = "ribbonItemGroup2";
            this.ribbonItemGroup2.Text = "ribbonItemGroup2";
            // 
            // ribbonButton8
            // 
            this.ribbonButton8.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton8.Image")));
            this.ribbonButton8.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton8.LargeImage")));
            this.ribbonButton8.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton8.Name = "ribbonButton8";
            this.ribbonButton8.SmallImage = global::RibbonDemo.Properties.Resources.bold16;
            this.ribbonButton8.Text = "ribbonButton8";
            // 
            // ribbonButton9
            // 
            this.ribbonButton9.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton9.Image")));
            this.ribbonButton9.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton9.LargeImage")));
            this.ribbonButton9.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton9.Name = "ribbonButton9";
            this.ribbonButton9.SmallImage = global::RibbonDemo.Properties.Resources.italic16;
            this.ribbonButton9.Text = "ribbonButton9";
            // 
            // ribbonButton10
            // 
            this.ribbonButton10.DropDownItems.Add(this.ribbonButton16);
            this.ribbonButton10.DropDownItems.Add(this.ribbonButton17);
            this.ribbonButton10.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton10.Image")));
            this.ribbonButton10.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton10.LargeImage")));
            this.ribbonButton10.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton10.Name = "ribbonButton10";
            this.ribbonButton10.SmallImage = global::RibbonDemo.Properties.Resources.underline16;
            this.ribbonButton10.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.SplitDropDown;
            this.ribbonButton10.Text = "ribbonButton10";
            // 
            // ribbonButton16
            // 
            this.ribbonButton16.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton16.Enabled = false;
            this.ribbonButton16.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton16.Image")));
            this.ribbonButton16.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton16.LargeImage")));
            this.ribbonButton16.Name = "ribbonButton16";
            this.ribbonButton16.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton16.SmallImage")));
            this.ribbonButton16.Text = "Underline";
            // 
            // ribbonButton17
            // 
            this.ribbonButton17.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton17.Enabled = false;
            this.ribbonButton17.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton17.Image")));
            this.ribbonButton17.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton17.LargeImage")));
            this.ribbonButton17.Name = "ribbonButton17";
            this.ribbonButton17.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton17.SmallImage")));
            this.ribbonButton17.Text = "Double Underline";
            // 
            // ribbonButton11
            // 
            this.ribbonButton11.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton11.Image")));
            this.ribbonButton11.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton11.LargeImage")));
            this.ribbonButton11.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton11.Name = "ribbonButton11";
            this.ribbonButton11.SmallImage = global::RibbonDemo.Properties.Resources.strikethru16;
            this.ribbonButton11.Text = "ribbonButton11";
            // 
            // ribbonButton12
            // 
            this.ribbonButton12.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton12.Image")));
            this.ribbonButton12.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton12.LargeImage")));
            this.ribbonButton12.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton12.Name = "ribbonButton12";
            this.ribbonButton12.SmallImage = global::RibbonDemo.Properties.Resources.subindex16;
            this.ribbonButton12.Text = "ribbonButton12";
            // 
            // ribbonButton13
            // 
            this.ribbonButton13.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton13.Image")));
            this.ribbonButton13.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton13.LargeImage")));
            this.ribbonButton13.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton13.Name = "ribbonButton13";
            this.ribbonButton13.SmallImage = global::RibbonDemo.Properties.Resources.superindex16;
            this.ribbonButton13.Text = "ribbonButton13";
            // 
            // ribbonSeparator3
            // 
            this.ribbonSeparator3.Name = "ribbonSeparator3";
            // 
            // ribbonItemGroup3
            // 
            this.ribbonItemGroup3.Items.Add(this.ribbonButton15);
            this.ribbonItemGroup3.Items.Add(this.ribbonButton18);
            this.ribbonItemGroup3.Name = "ribbonItemGroup3";
            // 
            // ribbonButton15
            // 
            this.ribbonButton15.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton15.Image")));
            this.ribbonButton15.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton15.LargeImage")));
            this.ribbonButton15.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton15.Name = "ribbonButton15";
            this.ribbonButton15.SmallImage = global::RibbonDemo.Properties.Resources.fontsizeincrease16;
            this.ribbonButton15.Text = "ribbonButton15";
            // 
            // ribbonButton18
            // 
            this.ribbonButton18.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton18.Image")));
            this.ribbonButton18.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton18.LargeImage")));
            this.ribbonButton18.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton18.Name = "ribbonButton18";
            this.ribbonButton18.SmallImage = global::RibbonDemo.Properties.Resources.fontsizedecrease16;
            this.ribbonButton18.Text = "ribbonButton18";
            // 
            // ribbonButton14
            // 
            this.ribbonButton14.DropDownItems.Add(this.ribbonButton19);
            this.ribbonButton14.DropDownItems.Add(this.ribbonButton20);
            this.ribbonButton14.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton14.Image")));
            this.ribbonButton14.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton14.LargeImage")));
            this.ribbonButton14.MaxSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Compact;
            this.ribbonButton14.Name = "ribbonButton14";
            this.ribbonButton14.SmallImage = global::RibbonDemo.Properties.Resources.casing16;
            this.ribbonButton14.Style = Majorsilence.Forms.Ribbons.RibbonButtonStyle.DropDown;
            this.ribbonButton14.Text = "ribbonButton14";
            // 
            // ribbonButton19
            // 
            this.ribbonButton19.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton19.Enabled = false;
            this.ribbonButton19.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton19.Image")));
            this.ribbonButton19.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton19.LargeImage")));
            this.ribbonButton19.Name = "ribbonButton19";
            this.ribbonButton19.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton19.SmallImage")));
            this.ribbonButton19.Text = "Upper";
            // 
            // ribbonButton20
            // 
            this.ribbonButton20.DropDownArrowDirection = Majorsilence.Forms.Ribbons.RibbonArrowDirection.Left;
            this.ribbonButton20.Enabled = false;
            this.ribbonButton20.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton20.Image")));
            this.ribbonButton20.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton20.LargeImage")));
            this.ribbonButton20.Name = "ribbonButton20";
            this.ribbonButton20.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton20.SmallImage")));
            this.ribbonButton20.Text = "Lower";
            // 
            // ribbonPanel2
            // 
            this.ribbonPanel2.Items.Add(this.ribbonCheckBox1);
            this.ribbonPanel2.Items.Add(this.ribbonUpDown1);
            this.ribbonPanel2.Items.Add(this.ribbonTextBox1);
            this.ribbonPanel2.Items.Add(this.ribbonSeparator1);
            this.ribbonPanel2.Items.Add(this.ribbonButtonList1);
            this.ribbonPanel2.Name = "ribbonPanel2";
            this.ribbonPanel2.Text = "ribbonPanel2";
            // 
            // ribbonCheckBox1
            // 
            this.ribbonCheckBox1.Name = "ribbonCheckBox1";
            this.ribbonCheckBox1.Text = "ribbonCheckBox1";
            // 
            // ribbonUpDown1
            // 
            this.ribbonUpDown1.Name = "ribbonUpDown1";
            this.ribbonUpDown1.Text = "ribbonUpDown1";
            this.ribbonUpDown1.TextBoxText = "";
            this.ribbonUpDown1.TextBoxWidth = 50;
            // 
            // ribbonTextBox1
            // 
            this.ribbonTextBox1.Name = "ribbonTextBox1";
            this.ribbonTextBox1.Text = "ribbonTextBox1";
            this.ribbonTextBox1.TextBoxText = "";
            // 
            // ribbonSeparator1
            // 
            this.ribbonSeparator1.Name = "ribbonSeparator1";
            // 
            // ribbonButtonList1
            // 
            this.ribbonButtonList1.Buttons.Add(this.ribbonButton4);
            this.ribbonButtonList1.ButtonsSizeMode = Majorsilence.Forms.Ribbons.RibbonElementSizeMode.Large;
            this.ribbonButtonList1.FlowToBottom = false;
            this.ribbonButtonList1.ItemsSizeInDropwDownMode = new System.Drawing.Size(7, 5);
            this.ribbonButtonList1.Name = "ribbonButtonList1";
            this.ribbonButtonList1.Text = "ribbonButtonList1";
            // 
            // ribbonButton4
            // 
            this.ribbonButton4.Image = global::RibbonDemo.Properties.Resources.word2003doc32;
            this.ribbonButton4.LargeImage = global::RibbonDemo.Properties.Resources.word2003doc32;
            this.ribbonButton4.Name = "ribbonButton4";
            this.ribbonButton4.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton4.SmallImage")));
            this.ribbonButton4.Text = "ribbonButton4";
            // 
            // ribbonPanel3
            // 
            this.ribbonPanel3.Items.Add(this.ribbonHost1);
            this.ribbonPanel3.Name = "ribbonPanel3";
            this.ribbonPanel3.Text = "ribbonPanel3";
            // 
            // ribbonHost1
            // 
            this.ribbonHost1.HostedControl = null;
            this.ribbonHost1.Name = "ribbonHost1";
            this.ribbonHost1.Text = "ribbonHost1";
            // 
            // ribbonTab2
            // 
            this.ribbonTab2.Name = "ribbonTab2";
            this.ribbonTab2.Panels.Add(this.ribbonPanel13);
            this.ribbonTab2.Text = "Font";
            // 
            // ribbonPanel13
            // 
            this.ribbonPanel13.Items.Add(this.ribbonButton37);
            this.ribbonPanel13.Items.Add(this.FontEnableDisableHomeButton);
            this.ribbonPanel13.Name = "ribbonPanel13";
            this.ribbonPanel13.Text = "ribbonPanel13";
            // 
            // ribbonButton37
            // 
            this.ribbonButton37.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton37.Image")));
            this.ribbonButton37.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton37.LargeImage")));
            this.ribbonButton37.Name = "ribbonButton37";
            this.ribbonButton37.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton37.SmallImage")));
            this.ribbonButton37.Text = "ribbonButton37";
            this.ribbonButton37.Click += new System.EventHandler(this.ribbonButton37_Click);
            // 
            // FontEnableDisableHomeButton
            // 
            this.FontEnableDisableHomeButton.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("FontEnableDisableHomeButton.Image")));
            this.FontEnableDisableHomeButton.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("FontEnableDisableHomeButton.LargeImage")));
            this.FontEnableDisableHomeButton.Name = "FontEnableDisableHomeButton";
            this.FontEnableDisableHomeButton.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("FontEnableDisableHomeButton.SmallImage")));
            this.FontEnableDisableHomeButton.Text = "Enable/Disable Home Tab";
            this.FontEnableDisableHomeButton.Click += new System.EventHandler(this.FontEnableDisableHomeButton_Click);
            // 
            // ribbonTab5
            // 
            this.ribbonTab5.Name = "ribbonTab5";
            this.ribbonTab5.Panels.Add(this.ribbonPanel7);
            this.ribbonTab5.Panels.Add(this.ribbonPanel8);
            this.ribbonTab5.Text = "Graphics";
            // 
            // ribbonPanel7
            // 
            this.ribbonPanel7.Items.Add(this.ribbonButton35);
            this.ribbonPanel7.Name = "ribbonPanel7";
            this.ribbonPanel7.Text = "ribbonPanel7";
            // 
            // ribbonButton35
            // 
            this.ribbonButton35.DropDownItems.Add(this.ribbonButton36);
            this.ribbonButton35.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton35.Image")));
            this.ribbonButton35.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton35.LargeImage")));
            this.ribbonButton35.Name = "ribbonButton35";
            this.ribbonButton35.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton35.SmallImage")));
            this.ribbonButton35.Text = "ribbonButton35";
            // 
            // ribbonButton36
            // 
            this.ribbonButton36.Enabled = false;
            this.ribbonButton36.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton36.Image")));
            this.ribbonButton36.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton36.LargeImage")));
            this.ribbonButton36.Name = "ribbonButton36";
            this.ribbonButton36.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton36.SmallImage")));
            this.ribbonButton36.Text = "ribbonButton36";
            // 
            // ribbonPanel8
            // 
            this.ribbonPanel8.Items.Add(this.ribbonCheckBox2);
            this.ribbonPanel8.Name = "ribbonPanel8";
            this.ribbonPanel8.Text = "ribbonPanel8";
            // 
            // ribbonCheckBox2
            // 
            this.ribbonCheckBox2.Name = "ribbonCheckBox2";
            this.ribbonCheckBox2.Text = "ribbonCheckBox2";
            // 
            // ribbonTab3
            // 
            this.ribbonTab3.Name = "ribbonTab3";
            this.ribbonTab3.Panels.Add(this.ribbonPanel9);
            this.ribbonTab3.Text = "Layout";
            // 
            // ribbonPanel9
            // 
            this.ribbonPanel9.Items.Add(this.ribbonUpDown2);
            this.ribbonPanel9.Name = "ribbonPanel9";
            this.ribbonPanel9.Text = "ribbonPanel9";
            // 
            // ribbonUpDown2
            // 
            this.ribbonUpDown2.Name = "ribbonUpDown2";
            this.ribbonUpDown2.Text = "ribbonUpDown2";
            this.ribbonUpDown2.TextBoxText = "";
            this.ribbonUpDown2.TextBoxWidth = 50;
            // 
            // ribbonTab6
            // 
            this.ribbonTab6.Context = this.ribbonContext1;
            this.ribbonTab6.Name = "ribbonTab6";
            this.ribbonTab6.Panels.Add(this.ribbonPanel10);
            this.ribbonTab6.Panels.Add(this.ribbonPanel11);
            this.ribbonTab6.Panels.Add(this.ribbonPanel12);
            this.ribbonTab6.Text = "Design";
            // 
            // ribbonPanel10
            // 
            this.ribbonPanel10.Name = "ribbonPanel10";
            this.ribbonPanel10.Text = "ribbonPanel10";
            // 
            // ribbonPanel11
            // 
            this.ribbonPanel11.Name = "ribbonPanel11";
            this.ribbonPanel11.Text = "ribbonPanel11";
            // 
            // ribbonPanel12
            // 
            this.ribbonPanel12.Items.Add(this.ribbonTextBox2);
            this.ribbonPanel12.Name = "ribbonPanel12";
            this.ribbonPanel12.Text = "ribbonPanel12";
            // 
            // ribbonTextBox2
            // 
            this.ribbonTextBox2.Name = "ribbonTextBox2";
            this.ribbonTextBox2.Text = "ribbonTextBox2";
            this.ribbonTextBox2.TextBoxText = "";
            // 
            // ribbonPanel5
            // 
            this.ribbonPanel5.Name = "ribbonPanel5";
            this.ribbonPanel5.Text = null;
            // 
            // ribbonButton27
            // 
            this.ribbonButton27.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton27.Image")));
            this.ribbonButton27.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton27.LargeImage")));
            this.ribbonButton27.Name = "ribbonButton27";
            this.ribbonButton27.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton27.SmallImage")));
            // 
            // ribbonPanel6
            // 
            this.ribbonPanel6.Name = "ribbonPanel6";
            this.ribbonPanel6.Text = null;
            // 
            // ribbonButton33
            // 
            this.ribbonButton33.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton33.Image")));
            this.ribbonButton33.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton33.LargeImage")));
            this.ribbonButton33.Name = "ribbonButton33";
            this.ribbonButton33.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton33.SmallImage")));
            // 
            // ribbonButton34
            // 
            this.ribbonButton34.Image = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton34.Image")));
            this.ribbonButton34.LargeImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton34.LargeImage")));
            this.ribbonButton34.Name = "ribbonButton34";
            this.ribbonButton34.SmallImage = ((Majorsilence.Forms.Drawing.Image)(resources.GetObject("ribbonButton34.SmallImage")));
            // 
            // ribbonSeparator4
            // 
            this.ribbonSeparator4.Name = "ribbonSeparator4";
            // 
            // ThemeBuilderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 621);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.ribbon1);
            this.KeyPreview = true;
            this.Name = "ThemeBuilderForm";
            this.Text = "ThemeBuilderForm";
            this.Load += new System.EventHandler(this.ThemeBuilderForm_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
//            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();         // 17/08/19: tajbender: Comment out cause this will crash
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Ribbon ribbon1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private TextBox txtThemeFile;
        private GroupBox groupBox1;
        private Button btThemeSaveXML;
        private Button btThemeSaveIni;
        private Label label10;
        private Label label9;
        private Label label4;
        private TextBox txtDateCreated;
        private TextBox txtAuthorWebsite;
        private TextBox txtAuthorEmail;
        private TextBox txtAuthor;
        private TextBox txtThemeName;
        private Label label3;
        private Label label2;
        private Button btLoadFile;
        private TextBox textBox1;
        private Label label1;
        private Button btGenerateThemeClass;
        private TableLayoutPanel tableLayoutPanel1;
        private Label c1;
        private Label c2;
        private Label c3;
        private Label c4;
        private RibbonButton DummyAppButton;
        private RibbonTab ribbonTab1;
        private RibbonPanel ribbonPanel1;
        private RibbonButton ribbonButton3;
        private RibbonPanel ribbonPanel2;
        private RibbonCheckBox ribbonCheckBox1;
        private RibbonUpDown ribbonUpDown1;
        private RibbonTextBox ribbonTextBox1;
        private RibbonSeparator ribbonSeparator1;
        private RibbonButtonList ribbonButtonList1;
        private RibbonButton ribbonButton4;
        private RibbonOrbMenuItem ribbonOrbMenuItem1;
        private RibbonOrbMenuItem ribbonOrbMenuItem2;
        private RibbonOrbOptionButton ribbonOrbOptionButton1;
        private RibbonOrbRecentItem ribbonOrbRecentItem1;
        private RibbonOrbRecentItem ribbonOrbRecentItem2;
        private Label lblLoadTheme;
        private ComboBox cboChooseTheme;
        private Label label5;
        private ComboBox cboOfficeStyle;
        private SplitContainer splitContainer1;
        private NaviMain naviMain1;
        private Label c5;
        private RibbonButton ribbonButton7;
        private RibbonPanel ribbonPanel4;
        private RibbonItemGroup ribbonItemGroup2;
        private RibbonComboBox ribbonComboBox2;
        private RibbonComboBox ribbonComboBox3;
        private RibbonButton ribbonButton8;
        private RibbonButton ribbonButton9;
        private RibbonButton ribbonButton10;
        private RibbonButton ribbonButton11;
        private RibbonButton ribbonButton12;
        private RibbonButton ribbonButton13;
        private RibbonButton ribbonButton16;
        private RibbonButton ribbonButton17;
        private RibbonItemGroup ribbonItemGroup3;
        private RibbonButton ribbonButton15;
        private RibbonButton ribbonButton18;
        private RibbonButton ribbonButton14;
        private RibbonButton ribbonButton19;
        private RibbonButton ribbonButton20;
        private RibbonSeparator ribbonSeparator3;
        private Label c6;
        private RibbonSeparator ribbonSeparator4;
        private RibbonButton ribbonButton1;
        private RibbonButton ribbonButton5;
        private RibbonButton ribbonButton6;
        private RibbonButton ribbonButton21;
        private RibbonButton ribbonButton22;
        private RibbonButton ribbonButton23;
        private RibbonButton ribbonButton24;
        private RibbonButton ribbonButton25;
        private RibbonButton ribbonButton26;
        private RibbonButton ribbonButton29;
        private RibbonButton ribbonButton30;
        private RibbonButton ribbonButton28;
        private RibbonButton ribbonButton31;
        private RibbonButton ribbonButton32;
        private TableLayoutPanel tableLayoutPanel2;
        private RibbonSeparator ribbonSeparator2;
        private RibbonPanel ribbonPanel3;
        private RibbonHost ribbonHost1;
        private RibbonPanel ribbonPanel5;
        private RibbonButton ribbonButton27;
        private RibbonPanel ribbonPanel6;
        private RibbonButton ribbonButton33;
        private RibbonButton ribbonButton34;
        private RibbonTab ribbonTab5;
        private RibbonTab ribbonTab6;
        private RibbonButton ribbonButton2;
        private RibbonTab ribbonTab3;
        private RibbonTab ribbonTab2;
        private RibbonPanel ribbonPanel7;
        private RibbonButton ribbonButton35;
        private RibbonButton ribbonButton36;
        private RibbonPanel ribbonPanel8;
        private RibbonCheckBox ribbonCheckBox2;
        private RibbonPanel ribbonPanel9;
        private RibbonUpDown ribbonUpDown2;
        private RibbonPanel ribbonPanel10;
        private RibbonPanel ribbonPanel11;
        private RibbonPanel ribbonPanel12;
        private RibbonTextBox ribbonTextBox2;
        private RibbonPanel ribbonPanel13;
        private RibbonButton ribbonButton37;
        private RibbonContext ribbonContext1;
        private RibbonButton FontEnableDisableHomeButton;
    }
}