namespace _GraphicsWF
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
            this.canvas = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.R1 = new System.Windows.Forms.TrackBar();
            this.G1 = new System.Windows.Forms.TrackBar();
            this.B1 = new System.Windows.Forms.TrackBar();
            this.R2 = new System.Windows.Forms.TrackBar();
            this.G2 = new System.Windows.Forms.TrackBar();
            this.B2 = new System.Windows.Forms.TrackBar();
            this.label3 = new System.Windows.Forms.Label();
            this.width2 = new System.Windows.Forms.TrackBar();
            this.width1 = new System.Windows.Forms.TrackBar();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.R1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.G1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.B1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.R2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.G2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.B2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.width2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.width1)).BeginInit();
            this.SuspendLayout();
            // 
            // canvas
            // 
            this.canvas.BackColor = System.Drawing.Color.White;
            this.canvas.Location = new System.Drawing.Point(20, 20);
            this.canvas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(861, 567);
            this.canvas.TabIndex = 0;
            this.canvas.TabStop = false;
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.canvas_Paint);
            this.canvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseDown);
            this.canvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseMove);
            this.canvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(908, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Szín 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label2.Location = new System.Drawing.Point(908, 217);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 32);
            this.label2.TabIndex = 5;
            this.label2.Text = "Szín 2";
            // 
            // R1
            // 
            this.R1.Location = new System.Drawing.Point(933, 44);
            this.R1.Maximum = 255;
            this.R1.Name = "R1";
            this.R1.Size = new System.Drawing.Size(261, 69);
            this.R1.TabIndex = 2;
            this.R1.Scroll += new System.EventHandler(this.R1_Scroll);
            // 
            // G1
            // 
            this.G1.Location = new System.Drawing.Point(933, 104);
            this.G1.Maximum = 255;
            this.G1.Name = "G1";
            this.G1.Size = new System.Drawing.Size(261, 69);
            this.G1.TabIndex = 3;
            this.G1.Scroll += new System.EventHandler(this.G1_Scroll);
            // 
            // B1
            // 
            this.B1.Location = new System.Drawing.Point(933, 164);
            this.B1.Maximum = 255;
            this.B1.Name = "B1";
            this.B1.Size = new System.Drawing.Size(261, 69);
            this.B1.TabIndex = 4;
            this.B1.Scroll += new System.EventHandler(this.B1_Scroll);
            // 
            // R2
            // 
            this.R2.Location = new System.Drawing.Point(933, 263);
            this.R2.Maximum = 255;
            this.R2.Name = "R2";
            this.R2.Size = new System.Drawing.Size(261, 69);
            this.R2.TabIndex = 6;
            this.R2.Scroll += new System.EventHandler(this.R2_Scroll);
            // 
            // G2
            // 
            this.G2.Location = new System.Drawing.Point(933, 323);
            this.G2.Maximum = 255;
            this.G2.Name = "G2";
            this.G2.Size = new System.Drawing.Size(261, 69);
            this.G2.TabIndex = 7;
            this.G2.Scroll += new System.EventHandler(this.G2_Scroll);
            // 
            // B2
            // 
            this.B2.Location = new System.Drawing.Point(933, 383);
            this.B2.Maximum = 255;
            this.B2.Name = "B2";
            this.B2.Size = new System.Drawing.Size(261, 69);
            this.B2.TabIndex = 8;
            this.B2.Scroll += new System.EventHandler(this.B2_Scroll);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label3.Location = new System.Drawing.Point(908, 443);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 32);
            this.label3.TabIndex = 9;
            this.label3.Text = "Vastagság";
            // 
            // width2
            // 
            this.width2.Location = new System.Drawing.Point(902, 548);
            this.width2.Maximum = 20;
            this.width2.Minimum = 1;
            this.width2.Name = "width2";
            this.width2.Size = new System.Drawing.Size(273, 69);
            this.width2.TabIndex = 11;
            this.width2.Value = 1;
            this.width2.Scroll += new System.EventHandler(this.width2_Scroll);
            // 
            // width1
            // 
            this.width1.Location = new System.Drawing.Point(902, 488);
            this.width1.Maximum = 20;
            this.width1.Minimum = 1;
            this.width1.Name = "width1";
            this.width1.Size = new System.Drawing.Size(273, 69);
            this.width1.TabIndex = 10;
            this.width1.Value = 1;
            this.width1.Scroll += new System.EventHandler(this.width1_Scroll);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label4.Location = new System.Drawing.Point(896, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 32);
            this.label4.TabIndex = 12;
            this.label4.Text = "R";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label5.Location = new System.Drawing.Point(896, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 32);
            this.label5.TabIndex = 13;
            this.label5.Text = "G";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label6.Location = new System.Drawing.Point(897, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 32);
            this.label6.TabIndex = 14;
            this.label6.Text = "B";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label7.Location = new System.Drawing.Point(897, 383);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 32);
            this.label7.TabIndex = 17;
            this.label7.Text = "B";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label8.Location = new System.Drawing.Point(896, 323);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 32);
            this.label8.TabIndex = 16;
            this.label8.Text = "G";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label9.Location = new System.Drawing.Point(896, 263);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(36, 32);
            this.label9.TabIndex = 15;
            this.label9.Text = "R";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1206, 611);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.width2);
            this.Controls.Add(this.width1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.B2);
            this.Controls.Add(this.G2);
            this.Controls.Add(this.R2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.B1);
            this.Controls.Add(this.G1);
            this.Controls.Add(this.R1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.canvas);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.R1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.G1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.B1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.R2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.G2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.B2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.width2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.width1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox canvas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TrackBar R1;
        private System.Windows.Forms.TrackBar G1;
        private System.Windows.Forms.TrackBar B1;
        private System.Windows.Forms.TrackBar R2;
        private System.Windows.Forms.TrackBar G2;
        private System.Windows.Forms.TrackBar B2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar width2;
        private System.Windows.Forms.TrackBar width1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
    }
}

