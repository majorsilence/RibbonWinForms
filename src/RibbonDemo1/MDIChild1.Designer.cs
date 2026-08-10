using System.ComponentModel;
using Majorsilence.Forms;

namespace RibbonDemo
{
   partial class MDIChild1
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
         this.label1 = new Majorsilence.Forms.Label();
         this.SuspendLayout();
         // 
         // label1
         // 
         this.label1.Dock = Majorsilence.Forms.DockStyle.Fill;
         this.label1.Font = new Majorsilence.Forms.Drawing.Font("Microsoft Sans Serif", 9.75F, Majorsilence.Forms.Drawing.FontStyle.Bold, Majorsilence.Forms.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.label1.Location = new System.Drawing.Point(0, 0);
         this.label1.Name = "label1";
         this.label1.Size = new System.Drawing.Size(284, 262);
         this.label1.TabIndex = 0;
         this.label1.Text = "This is Form No. 1";
         this.label1.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleCenter;
         // 
         // MDIChild1
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.Font;
         this.BackColor = System.Drawing.Color.LightBlue;
         this.ClientSize = new System.Drawing.Size(284, 262);
         this.Controls.Add(this.label1);
         this.Name = "MDIChild1";
         this.Text = "MDIChild1";
         this.ResumeLayout(false);

      }

      #endregion

      private Label label1;
   }
}