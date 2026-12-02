using System;

namespace CS_330_Freyn
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.lblRed = new System.Windows.Forms.Label();
            this.lblBlue = new System.Windows.Forms.Label();
            this.lblGreen = new System.Windows.Forms.Label();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.trackBar2 = new System.Windows.Forms.TrackBar();
            this.trackBar3 = new System.Windows.Forms.TrackBar();
            this.lblHexCode = new System.Windows.Forms.Label();
            this.lblRGB = new System.Windows.Forms.Label();
            this.lblBrightness = new System.Windows.Forms.Label();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.lblPanelColor = new System.Windows.Forms.Label();
            this.pnlColorPreview = new System.Windows.Forms.Panel();
            this.btnMixColor = new System.Windows.Forms.Button();
            this.btnAddPalette = new System.Windows.Forms.Button();
            this.grpPalette = new System.Windows.Forms.GroupBox();
            this.frstPalette = new System.Windows.Forms.ListBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar3)).BeginInit();
            this.grpPreview.SuspendLayout();
            this.grpPalette.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRed
            // 
            this.lblRed.AutoSize = true;
            this.lblRed.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRed.Location = new System.Drawing.Point(0, 0);
            this.lblRed.Name = "lblRed";
            this.lblRed.Size = new System.Drawing.Size(38, 17);
            this.lblRed.TabIndex = 0;
            this.lblRed.Text = "Red:";
            this.lblRed.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblBlue
            // 
            this.lblBlue.AutoSize = true;
            this.lblBlue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBlue.Location = new System.Drawing.Point(0, 128);
            this.lblBlue.Name = "lblBlue";
            this.lblBlue.Size = new System.Drawing.Size(36, 17);
            this.lblBlue.TabIndex = 3;
            this.lblBlue.Text = "Blue";
            // 
            // lblGreen
            // 
            this.lblGreen.AutoSize = true;
            this.lblGreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblGreen.Location = new System.Drawing.Point(0, 58);
            this.lblGreen.Name = "lblGreen";
            this.lblGreen.Size = new System.Drawing.Size(52, 17);
            this.lblGreen.TabIndex = 4;
            this.lblGreen.Text = "Green:";
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(44, 0);
            this.trackBar1.Maximum = 255;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(200, 45);
            this.trackBar1.TabIndex = 5;
            this.trackBar1.TickFrequency = 25;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // trackBar2
            // 
            this.trackBar2.Location = new System.Drawing.Point(44, 128);
            this.trackBar2.Maximum = 255;
            this.trackBar2.Name = "trackBar2";
            this.trackBar2.Size = new System.Drawing.Size(200, 45);
            this.trackBar2.TabIndex = 6;
            this.trackBar2.TickFrequency = 25;
            // 
            // trackBar3
            // 
            this.trackBar3.Location = new System.Drawing.Point(44, 58);
            this.trackBar3.Maximum = 255;
            this.trackBar3.Name = "trackBar3";
            this.trackBar3.Size = new System.Drawing.Size(200, 45);
            this.trackBar3.TabIndex = 7;
            this.trackBar3.TickFrequency = 25;
            // 
            // lblHexCode
            // 
            this.lblHexCode.AutoSize = true;
            this.lblHexCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblHexCode.Location = new System.Drawing.Point(0, 208);
            this.lblHexCode.Name = "lblHexCode";
            this.lblHexCode.Size = new System.Drawing.Size(73, 17);
            this.lblHexCode.TabIndex = 8;
            this.lblHexCode.Text = "Hex Code:";
            // 
            // lblRGB
            // 
            this.lblRGB.AutoSize = true;
            this.lblRGB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblRGB.Location = new System.Drawing.Point(0, 235);
            this.lblRGB.Name = "lblRGB";
            this.lblRGB.Size = new System.Drawing.Size(42, 17);
            this.lblRGB.TabIndex = 9;
            this.lblRGB.Text = "RGB:";
            // 
            // lblBrightness
            // 
            this.lblBrightness.AutoSize = true;
            this.lblBrightness.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBrightness.Location = new System.Drawing.Point(0, 263);
            this.lblBrightness.Name = "lblBrightness";
            this.lblBrightness.Size = new System.Drawing.Size(79, 17);
            this.lblBrightness.TabIndex = 10;
            this.lblBrightness.Text = "Brightness:";
            this.lblBrightness.Click += new System.EventHandler(this.lblBrightness_Click);
            // 
            // grpPreview
            // 
            this.grpPreview.Controls.Add(this.pnlColorPreview);
            this.grpPreview.Controls.Add(this.lblPanelColor);
            this.grpPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpPreview.Location = new System.Drawing.Point(275, 12);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(115, 150);
            this.grpPreview.TabIndex = 11;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Current Color:";
            // 
            // lblPanelColor
            // 
            this.lblPanelColor.AutoSize = true;
            this.lblPanelColor.Location = new System.Drawing.Point(3, 16);
            this.lblPanelColor.Name = "lblPanelColor";
            this.lblPanelColor.Size = new System.Drawing.Size(123, 17);
            this.lblPanelColor.TabIndex = 0;
            this.lblPanelColor.Text = "(hex code display)";
            // 
            // pnlColorPreview
            // 
            this.pnlColorPreview.Location = new System.Drawing.Point(6, 44);
            this.pnlColorPreview.Name = "pnlColorPreview";
            this.pnlColorPreview.Size = new System.Drawing.Size(100, 100);
            this.pnlColorPreview.TabIndex = 12;
            // 
            // btnMixColor
            // 
            this.btnMixColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnMixColor.Location = new System.Drawing.Point(44, 324);
            this.btnMixColor.Name = "btnMixColor";
            this.btnMixColor.Size = new System.Drawing.Size(185, 30);
            this.btnMixColor.TabIndex = 12;
            this.btnMixColor.Text = "Mix with Last Color";
            this.btnMixColor.UseVisualStyleBackColor = true;
            // 
            // btnAddPalette
            // 
            this.btnAddPalette.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAddPalette.Location = new System.Drawing.Point(235, 324);
            this.btnAddPalette.Name = "btnAddPalette";
            this.btnAddPalette.Size = new System.Drawing.Size(185, 30);
            this.btnAddPalette.TabIndex = 13;
            this.btnAddPalette.Text = "Add to Palette";
            this.btnAddPalette.UseVisualStyleBackColor = true;
            // 
            // grpPalette
            // 
            this.grpPalette.Controls.Add(this.frstPalette);
            this.grpPalette.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpPalette.Location = new System.Drawing.Point(44, 369);
            this.grpPalette.Name = "grpPalette";
            this.grpPalette.Size = new System.Drawing.Size(375, 100);
            this.grpPalette.TabIndex = 14;
            this.grpPalette.TabStop = false;
            this.grpPalette.Text = "Saved Palette:";
            // 
            // frstPalette
            // 
            this.frstPalette.FormattingEnabled = true;
            this.frstPalette.ItemHeight = 16;
            this.frstPalette.Location = new System.Drawing.Point(6, 16);
            this.frstPalette.Name = "frstPalette";
            this.frstPalette.Size = new System.Drawing.Size(365, 68);
            this.frstPalette.TabIndex = 16;
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnExport.Location = new System.Drawing.Point(50, 485);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 30);
            this.btnExport.TabIndex = 17;
            this.btnExport.Text = "Export Palette";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnClear.Location = new System.Drawing.Point(176, 485);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 30);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Clear Palette";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnRemove.Location = new System.Drawing.Point(300, 485);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(120, 30);
            this.btnRemove.TabIndex = 19;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(131, 295);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 588);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.grpPalette);
            this.Controls.Add(this.btnAddPalette);
            this.Controls.Add(this.btnMixColor);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.lblBrightness);
            this.Controls.Add(this.lblRGB);
            this.Controls.Add(this.lblHexCode);
            this.Controls.Add(this.trackBar3);
            this.Controls.Add(this.trackBar2);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.lblGreen);
            this.Controls.Add(this.lblBlue);
            this.Controls.Add(this.lblRed);
            this.Name = "Form1";
            this.Text = "RGB Color Mixer + Palette Generator";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar3)).EndInit();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            this.grpPalette.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label lblRed;
        private System.Windows.Forms.Label lblBlue;
        private System.Windows.Forms.Label lblGreen;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.TrackBar trackBar2;
        private System.Windows.Forms.TrackBar trackBar3;
        private System.Windows.Forms.Label lblHexCode;
        private System.Windows.Forms.Label lblRGB;
        private System.Windows.Forms.Label lblBrightness;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.Label lblPanelColor;
        private System.Windows.Forms.Panel pnlColorPreview;
        private System.Windows.Forms.Button btnMixColor;
        private System.Windows.Forms.Button btnAddPalette;
        private System.Windows.Forms.GroupBox grpPalette;
        private System.Windows.Forms.ListBox frstPalette;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label label3;
    }
}

