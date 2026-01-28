namespace Proiect
{
    partial class UpdateTranzactieForm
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
			this.pretNumericUpDown = new System.Windows.Forms.NumericUpDown();
			this.varstaNumericUpDown = new System.Windows.Forms.NumericUpDown();
			this.avansLabel = new System.Windows.Forms.Label();
			this.avansNumericUpDown = new System.Windows.Forms.NumericUpDown();
			this.statusPlataComboBox = new System.Windows.Forms.ComboBox();
			this.returnButton = new System.Windows.Forms.Button();
			this.submitButton = new System.Windows.Forms.Button();
			this.tipPlataTextBox = new System.Windows.Forms.TextBox();
			this.tipPlataLabel = new System.Windows.Forms.Label();
			this.informatiiPlataLabel = new System.Windows.Forms.Label();
			this.statusPlataLabel = new System.Windows.Forms.Label();
			this.pretServiciuLabel = new System.Windows.Forms.Label();
			this.informatiiServiciuLabel = new System.Windows.Forms.Label();
			this.informatiiTuristLabel = new System.Windows.Forms.Label();
			this.numeServiciuTextBox = new System.Windows.Forms.TextBox();
			this.numeServiciuLabel = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.prenumeTextBox = new System.Windows.Forms.TextBox();
			this.numeTextBox = new System.Windows.Forms.TextBox();
			this.prenumeTuristLabel = new System.Windows.Forms.Label();
			this.numeTuristLabel = new System.Windows.Forms.Label();
			this.imaginePlaja = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pretNumericUpDown)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.varstaNumericUpDown)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.avansNumericUpDown)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.imaginePlaja)).BeginInit();
			this.SuspendLayout();
			// 
			// pretNumericUpDown
			// 
			this.pretNumericUpDown.Location = new System.Drawing.Point(112, 221);
			this.pretNumericUpDown.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
			this.pretNumericUpDown.Name = "pretNumericUpDown";
			this.pretNumericUpDown.Size = new System.Drawing.Size(238, 20);
			this.pretNumericUpDown.TabIndex = 45;
			// 
			// varstaNumericUpDown
			// 
			this.varstaNumericUpDown.Location = new System.Drawing.Point(112, 106);
			this.varstaNumericUpDown.Name = "varstaNumericUpDown";
			this.varstaNumericUpDown.Size = new System.Drawing.Size(236, 20);
			this.varstaNumericUpDown.TabIndex = 44;
			// 
			// avansLabel
			// 
			this.avansLabel.AutoSize = true;
			this.avansLabel.Location = new System.Drawing.Point(400, 289);
			this.avansLabel.Name = "avansLabel";
			this.avansLabel.Size = new System.Drawing.Size(54, 13);
			this.avansLabel.TabIndex = 43;
			this.avansLabel.Text = "Avans (%)";
			// 
			// avansNumericUpDown
			// 
			this.avansNumericUpDown.Location = new System.Drawing.Point(375, 316);
			this.avansNumericUpDown.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
			this.avansNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
			this.avansNumericUpDown.Name = "avansNumericUpDown";
			this.avansNumericUpDown.Size = new System.Drawing.Size(120, 20);
			this.avansNumericUpDown.TabIndex = 42;
			this.avansNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.avansNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
			// 
			// statusPlataComboBox
			// 
			this.statusPlataComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.statusPlataComboBox.FormattingEnabled = true;
			this.statusPlataComboBox.Items.AddRange(new object[] {
            "Platita",
            "Avans"});
			this.statusPlataComboBox.Location = new System.Drawing.Point(110, 314);
			this.statusPlataComboBox.Name = "statusPlataComboBox";
			this.statusPlataComboBox.Size = new System.Drawing.Size(238, 21);
			this.statusPlataComboBox.TabIndex = 41;
			this.statusPlataComboBox.SelectedIndexChanged += new System.EventHandler(this.statusPlataComboBox_SelectedIndexChanged);
			// 
			// returnButton
			// 
			this.returnButton.BackColor = System.Drawing.Color.Brown;
			this.returnButton.Location = new System.Drawing.Point(646, 387);
			this.returnButton.Name = "returnButton";
			this.returnButton.Size = new System.Drawing.Size(131, 43);
			this.returnButton.TabIndex = 40;
			this.returnButton.Text = "&Return";
			this.returnButton.UseVisualStyleBackColor = false;
			this.returnButton.Click += new System.EventHandler(this.returnButton_Click);
			// 
			// submitButton
			// 
			this.submitButton.BackColor = System.Drawing.Color.DarkSeaGreen;
			this.submitButton.Location = new System.Drawing.Point(474, 157);
			this.submitButton.Name = "submitButton";
			this.submitButton.Size = new System.Drawing.Size(202, 89);
			this.submitButton.TabIndex = 39;
			this.submitButton.Text = "&Submit";
			this.submitButton.UseVisualStyleBackColor = false;
			this.submitButton.Click += new System.EventHandler(this.submitButton_Click);
			// 
			// tipPlataTextBox
			// 
			this.tipPlataTextBox.Location = new System.Drawing.Point(110, 345);
			this.tipPlataTextBox.Name = "tipPlataTextBox";
			this.tipPlataTextBox.Size = new System.Drawing.Size(238, 20);
			this.tipPlataTextBox.TabIndex = 38;
			// 
			// tipPlataLabel
			// 
			this.tipPlataLabel.Location = new System.Drawing.Point(46, 349);
			this.tipPlataLabel.Name = "tipPlataLabel";
			this.tipPlataLabel.Size = new System.Drawing.Size(74, 16);
			this.tipPlataLabel.TabIndex = 37;
			this.tipPlataLabel.Text = "Tip plata";
			// 
			// informatiiPlataLabel
			// 
			this.informatiiPlataLabel.AutoSize = true;
			this.informatiiPlataLabel.Location = new System.Drawing.Point(178, 289);
			this.informatiiPlataLabel.Name = "informatiiPlataLabel";
			this.informatiiPlataLabel.Size = new System.Drawing.Size(75, 13);
			this.informatiiPlataLabel.TabIndex = 36;
			this.informatiiPlataLabel.Text = "Informatii plata";
			// 
			// statusPlataLabel
			// 
			this.statusPlataLabel.Location = new System.Drawing.Point(30, 318);
			this.statusPlataLabel.Name = "statusPlataLabel";
			this.statusPlataLabel.Size = new System.Drawing.Size(74, 16);
			this.statusPlataLabel.TabIndex = 35;
			this.statusPlataLabel.Text = "Status plata";
			// 
			// pretServiciuLabel
			// 
			this.pretServiciuLabel.Location = new System.Drawing.Point(32, 223);
			this.pretServiciuLabel.Name = "pretServiciuLabel";
			this.pretServiciuLabel.Size = new System.Drawing.Size(74, 16);
			this.pretServiciuLabel.TabIndex = 34;
			this.pretServiciuLabel.Text = "Pret serviciu";
			// 
			// informatiiServiciuLabel
			// 
			this.informatiiServiciuLabel.AutoSize = true;
			this.informatiiServiciuLabel.Location = new System.Drawing.Point(178, 166);
			this.informatiiServiciuLabel.Name = "informatiiServiciuLabel";
			this.informatiiServiciuLabel.Size = new System.Drawing.Size(88, 13);
			this.informatiiServiciuLabel.TabIndex = 33;
			this.informatiiServiciuLabel.Text = "Informatii serviciu";
			// 
			// informatiiTuristLabel
			// 
			this.informatiiTuristLabel.AutoSize = true;
			this.informatiiTuristLabel.Location = new System.Drawing.Point(192, 20);
			this.informatiiTuristLabel.Name = "informatiiTuristLabel";
			this.informatiiTuristLabel.Size = new System.Drawing.Size(74, 13);
			this.informatiiTuristLabel.TabIndex = 32;
			this.informatiiTuristLabel.Text = "Informatii turist";
			// 
			// numeServiciuTextBox
			// 
			this.numeServiciuTextBox.Location = new System.Drawing.Point(112, 192);
			this.numeServiciuTextBox.Name = "numeServiciuTextBox";
			this.numeServiciuTextBox.Size = new System.Drawing.Size(238, 20);
			this.numeServiciuTextBox.TabIndex = 31;
			// 
			// numeServiciuLabel
			// 
			this.numeServiciuLabel.Location = new System.Drawing.Point(23, 195);
			this.numeServiciuLabel.Name = "numeServiciuLabel";
			this.numeServiciuLabel.Size = new System.Drawing.Size(74, 16);
			this.numeServiciuLabel.TabIndex = 30;
			this.numeServiciuLabel.Text = "Nume serviciu";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(35, 106);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(62, 13);
			this.label2.TabIndex = 29;
			this.label2.Text = "Varsta turist";
			// 
			// prenumeTextBox
			// 
			this.prenumeTextBox.Location = new System.Drawing.Point(112, 77);
			this.prenumeTextBox.Name = "prenumeTextBox";
			this.prenumeTextBox.Size = new System.Drawing.Size(238, 20);
			this.prenumeTextBox.TabIndex = 28;
			// 
			// numeTextBox
			// 
			this.numeTextBox.Location = new System.Drawing.Point(112, 49);
			this.numeTextBox.Name = "numeTextBox";
			this.numeTextBox.Size = new System.Drawing.Size(238, 20);
			this.numeTextBox.TabIndex = 27;
			// 
			// prenumeTuristLabel
			// 
			this.prenumeTuristLabel.Location = new System.Drawing.Point(23, 80);
			this.prenumeTuristLabel.Name = "prenumeTuristLabel";
			this.prenumeTuristLabel.Size = new System.Drawing.Size(74, 16);
			this.prenumeTuristLabel.TabIndex = 26;
			this.prenumeTuristLabel.Text = "Prenume turist";
			// 
			// numeTuristLabel
			// 
			this.numeTuristLabel.AutoSize = true;
			this.numeTuristLabel.Location = new System.Drawing.Point(37, 52);
			this.numeTuristLabel.Name = "numeTuristLabel";
			this.numeTuristLabel.Size = new System.Drawing.Size(60, 13);
			this.numeTuristLabel.TabIndex = 25;
			this.numeTuristLabel.Text = "Nume turist";
			// 
			// imaginePlaja
			// 
			this.imaginePlaja.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.imaginePlaja.Image = global::Proiect.Properties.Resources.capri;
			this.imaginePlaja.Location = new System.Drawing.Point(546, 12);
			this.imaginePlaja.Name = "imaginePlaja";
			this.imaginePlaja.Size = new System.Drawing.Size(312, 131);
			this.imaginePlaja.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.imaginePlaja.TabIndex = 46;
			this.imaginePlaja.TabStop = false;
			// 
			// UpdateTranzactieForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.imaginePlaja);
			this.Controls.Add(this.pretNumericUpDown);
			this.Controls.Add(this.varstaNumericUpDown);
			this.Controls.Add(this.avansLabel);
			this.Controls.Add(this.avansNumericUpDown);
			this.Controls.Add(this.statusPlataComboBox);
			this.Controls.Add(this.returnButton);
			this.Controls.Add(this.submitButton);
			this.Controls.Add(this.tipPlataTextBox);
			this.Controls.Add(this.tipPlataLabel);
			this.Controls.Add(this.informatiiPlataLabel);
			this.Controls.Add(this.statusPlataLabel);
			this.Controls.Add(this.pretServiciuLabel);
			this.Controls.Add(this.informatiiServiciuLabel);
			this.Controls.Add(this.informatiiTuristLabel);
			this.Controls.Add(this.numeServiciuTextBox);
			this.Controls.Add(this.numeServiciuLabel);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.prenumeTextBox);
			this.Controls.Add(this.numeTextBox);
			this.Controls.Add(this.prenumeTuristLabel);
			this.Controls.Add(this.numeTuristLabel);
			this.Name = "UpdateTranzactieForm";
			this.Text = "UpdateTranzactieForm";
			((System.ComponentModel.ISupportInitialize)(this.pretNumericUpDown)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.varstaNumericUpDown)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.avansNumericUpDown)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.imaginePlaja)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown pretNumericUpDown;
        private System.Windows.Forms.NumericUpDown varstaNumericUpDown;
        private System.Windows.Forms.Label avansLabel;
        private System.Windows.Forms.NumericUpDown avansNumericUpDown;
        private System.Windows.Forms.ComboBox statusPlataComboBox;
        private System.Windows.Forms.Button returnButton;
        private System.Windows.Forms.Button submitButton;
        private System.Windows.Forms.TextBox tipPlataTextBox;
        private System.Windows.Forms.Label tipPlataLabel;
        private System.Windows.Forms.Label informatiiPlataLabel;
        private System.Windows.Forms.Label statusPlataLabel;
        private System.Windows.Forms.Label pretServiciuLabel;
        private System.Windows.Forms.Label informatiiServiciuLabel;
        private System.Windows.Forms.Label informatiiTuristLabel;
        private System.Windows.Forms.TextBox numeServiciuTextBox;
        private System.Windows.Forms.Label numeServiciuLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox prenumeTextBox;
        private System.Windows.Forms.TextBox numeTextBox;
        private System.Windows.Forms.Label prenumeTuristLabel;
        private System.Windows.Forms.Label numeTuristLabel;
		private System.Windows.Forms.PictureBox imaginePlaja;
	}
}