
namespace Program2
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ageTxt = new System.Windows.Forms.TextBox();
            this.daysTxt = new System.Windows.Forms.TextBox();
            this.boatCombo = new System.Windows.Forms.ComboBox();
            this.peopleCombo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.yesRadio = new System.Windows.Forms.RadioButton();
            this.noRadio = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.jacketTxt = new System.Windows.Forms.TextBox();
            this.calcButton = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.boatLbl = new System.Windows.Forms.Label();
            this.peopleLbl = new System.Windows.Forms.Label();
            this.LJLbl = new System.Windows.Forms.Label();
            this.TotalLbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(239, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Age:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(239, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Days:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(239, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Boat:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(189, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "# of people:";
            // 
            // ageTxt
            // 
            this.ageTxt.Location = new System.Drawing.Point(294, 58);
            this.ageTxt.Name = "ageTxt";
            this.ageTxt.Size = new System.Drawing.Size(100, 26);
            this.ageTxt.TabIndex = 4;
            // 
            // daysTxt
            // 
            this.daysTxt.Location = new System.Drawing.Point(294, 97);
            this.daysTxt.Name = "daysTxt";
            this.daysTxt.Size = new System.Drawing.Size(100, 26);
            this.daysTxt.TabIndex = 5;
            // 
            // boatCombo
            // 
            this.boatCombo.FormattingEnabled = true;
            this.boatCombo.Items.AddRange(new object[] {
            "Speed Boat",
            "Pontoon Boat",
            "Canoe",
            "Houseboat",
            "Kayak"});
            this.boatCombo.Location = new System.Drawing.Point(294, 138);
            this.boatCombo.Name = "boatCombo";
            this.boatCombo.Size = new System.Drawing.Size(121, 28);
            this.boatCombo.TabIndex = 6;
            // 
            // peopleCombo
            // 
            this.peopleCombo.FormattingEnabled = true;
            this.peopleCombo.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.peopleCombo.Location = new System.Drawing.Point(294, 176);
            this.peopleCombo.Name = "peopleCombo";
            this.peopleCombo.Size = new System.Drawing.Size(121, 28);
            this.peopleCombo.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Location = new System.Drawing.Point(178, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(333, 114);
            this.label5.TabIndex = 8;
            this.label5.Text = "Purchase Life Jackets";
            // 
            // yesRadio
            // 
            this.yesRadio.AutoSize = true;
            this.yesRadio.Location = new System.Drawing.Point(206, 254);
            this.yesRadio.Name = "yesRadio";
            this.yesRadio.Size = new System.Drawing.Size(62, 24);
            this.yesRadio.TabIndex = 9;
            this.yesRadio.TabStop = true;
            this.yesRadio.Text = "Yes";
            this.yesRadio.UseVisualStyleBackColor = true;
            // 
            // noRadio
            // 
            this.noRadio.AutoSize = true;
            this.noRadio.Location = new System.Drawing.Point(206, 284);
            this.noRadio.Name = "noRadio";
            this.noRadio.Size = new System.Drawing.Size(54, 24);
            this.noRadio.TabIndex = 10;
            this.noRadio.TabStop = true;
            this.noRadio.Text = "No";
            this.noRadio.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(302, 256);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "How Many?";
            // 
            // jacketTxt
            // 
            this.jacketTxt.Location = new System.Drawing.Point(400, 253);
            this.jacketTxt.Name = "jacketTxt";
            this.jacketTxt.Size = new System.Drawing.Size(100, 26);
            this.jacketTxt.TabIndex = 12;
            // 
            // calcButton
            // 
            this.calcButton.Location = new System.Drawing.Point(182, 339);
            this.calcButton.Name = "calcButton";
            this.calcButton.Size = new System.Drawing.Size(329, 29);
            this.calcButton.TabIndex = 13;
            this.calcButton.Text = "Calculate";
            this.calcButton.UseVisualStyleBackColor = true;
            this.calcButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(182, 389);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 20);
            this.label7.TabIndex = 14;
            this.label7.Text = "Price of the Boat:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(182, 426);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(119, 20);
            this.label8.TabIndex = 15;
            this.label8.Text = "Price of People:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(182, 460);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(155, 20);
            this.label9.TabIndex = 16;
            this.label9.Text = "Price of Life Jackets:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(182, 520);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 20);
            this.label10.TabIndex = 17;
            this.label10.Text = "Grand Total:";
            // 
            // boatLbl
            // 
            this.boatLbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.boatLbl.Location = new System.Drawing.Point(393, 388);
            this.boatLbl.Name = "boatLbl";
            this.boatLbl.Size = new System.Drawing.Size(115, 20);
            this.boatLbl.TabIndex = 18;
            // 
            // peopleLbl
            // 
            this.peopleLbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.peopleLbl.Location = new System.Drawing.Point(393, 426);
            this.peopleLbl.Name = "peopleLbl";
            this.peopleLbl.Size = new System.Drawing.Size(115, 20);
            this.peopleLbl.TabIndex = 19;
            // 
            // LJLbl
            // 
            this.LJLbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LJLbl.Location = new System.Drawing.Point(393, 460);
            this.LJLbl.Name = "LJLbl";
            this.LJLbl.Size = new System.Drawing.Size(115, 20);
            this.LJLbl.TabIndex = 20;
            // 
            // TotalLbl
            // 
            this.TotalLbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TotalLbl.Location = new System.Drawing.Point(393, 519);
            this.TotalLbl.Name = "TotalLbl";
            this.TotalLbl.Size = new System.Drawing.Size(115, 20);
            this.TotalLbl.TabIndex = 21;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 602);
            this.Controls.Add(this.TotalLbl);
            this.Controls.Add(this.LJLbl);
            this.Controls.Add(this.peopleLbl);
            this.Controls.Add(this.boatLbl);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.calcButton);
            this.Controls.Add(this.jacketTxt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.noRadio);
            this.Controls.Add(this.yesRadio);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.peopleCombo);
            this.Controls.Add(this.boatCombo);
            this.Controls.Add(this.daysTxt);
            this.Controls.Add(this.ageTxt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox ageTxt;
        private System.Windows.Forms.TextBox daysTxt;
        private System.Windows.Forms.ComboBox boatCombo;
        private System.Windows.Forms.ComboBox peopleCombo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton yesRadio;
        private System.Windows.Forms.RadioButton noRadio;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox jacketTxt;
        private System.Windows.Forms.Button calcButton;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label boatLbl;
        private System.Windows.Forms.Label peopleLbl;
        private System.Windows.Forms.Label LJLbl;
        private System.Windows.Forms.Label TotalLbl;
    }
}

