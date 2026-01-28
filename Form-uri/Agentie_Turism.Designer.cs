namespace Proiect
{
    partial class Agentie_Turism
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
			this.menuStrip = new System.Windows.Forms.MenuStrip();
			this.modificareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.adaugaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.stergeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.salveazaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.txtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.binarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tranzactiiDataGridView = new System.Windows.Forms.DataGridView();
			this.txtSaveFileDialog = new System.Windows.Forms.SaveFileDialog();
			this.baniIncasatiButton = new System.Windows.Forms.Button();
			this.menuStrip.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.tranzactiiDataGridView)).BeginInit();
			this.SuspendLayout();
			// 
			// menuStrip
			// 
			this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modificareToolStripMenuItem,
            this.salveazaToolStripMenuItem});
			this.menuStrip.Location = new System.Drawing.Point(0, 0);
			this.menuStrip.Name = "menuStrip";
			this.menuStrip.Size = new System.Drawing.Size(1500, 24);
			this.menuStrip.TabIndex = 0;
			this.menuStrip.Text = "menuStrip1";
			// 
			// modificareToolStripMenuItem
			// 
			this.modificareToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaToolStripMenuItem,
            this.updateToolStripMenuItem,
            this.stergeToolStripMenuItem});
			this.modificareToolStripMenuItem.Name = "modificareToolStripMenuItem";
			this.modificareToolStripMenuItem.Size = new System.Drawing.Size(76, 20);
			this.modificareToolStripMenuItem.Text = "&Modificare";
			// 
			// adaugaToolStripMenuItem
			// 
			this.adaugaToolStripMenuItem.Name = "adaugaToolStripMenuItem";
			this.adaugaToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
			this.adaugaToolStripMenuItem.Text = "&Adauga";
			this.adaugaToolStripMenuItem.Click += new System.EventHandler(this.adaugaToolStripMenuItem_Click);
			// 
			// updateToolStripMenuItem
			// 
			this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
			this.updateToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
			this.updateToolStripMenuItem.Text = "&Update";
			this.updateToolStripMenuItem.Click += new System.EventHandler(this.updateToolStripMenuItem_Click);
			// 
			// stergeToolStripMenuItem
			// 
			this.stergeToolStripMenuItem.Name = "stergeToolStripMenuItem";
			this.stergeToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
			this.stergeToolStripMenuItem.Text = "&Sterge";
			this.stergeToolStripMenuItem.Click += new System.EventHandler(this.stergeToolStripMenuItem_Click);
			// 
			// salveazaToolStripMenuItem
			// 
			this.salveazaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.txtToolStripMenuItem,
            this.binarToolStripMenuItem});
			this.salveazaToolStripMenuItem.Name = "salveazaToolStripMenuItem";
			this.salveazaToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
			this.salveazaToolStripMenuItem.Text = "&Salveaza";
			// 
			// txtToolStripMenuItem
			// 
			this.txtToolStripMenuItem.Name = "txtToolStripMenuItem";
			this.txtToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
			this.txtToolStripMenuItem.Text = ".&txt";
			this.txtToolStripMenuItem.Click += new System.EventHandler(this.txtToolStripMenuItem_Click);
			// 
			// binarToolStripMenuItem
			// 
			this.binarToolStripMenuItem.Name = "binarToolStripMenuItem";
			this.binarToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
			this.binarToolStripMenuItem.Text = "&Binar";
			this.binarToolStripMenuItem.Click += new System.EventHandler(this.binarToolStripMenuItem_Click);
			// 
			// tranzactiiDataGridView
			// 
			this.tranzactiiDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.tranzactiiDataGridView.Location = new System.Drawing.Point(12, 41);
			this.tranzactiiDataGridView.Name = "tranzactiiDataGridView";
			this.tranzactiiDataGridView.Size = new System.Drawing.Size(878, 453);
			this.tranzactiiDataGridView.TabIndex = 1;
			this.tranzactiiDataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tranzactiiDataGridView_ColumnHeaderMouseClick);
			// 
			// baniIncasatiButton
			// 
			this.baniIncasatiButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.baniIncasatiButton.Location = new System.Drawing.Point(921, 88);
			this.baniIncasatiButton.Name = "baniIncasatiButton";
			this.baniIncasatiButton.Size = new System.Drawing.Size(159, 360);
			this.baniIncasatiButton.TabIndex = 2;
			this.baniIncasatiButton.Text = "Bani &totali incasati";
			this.baniIncasatiButton.UseVisualStyleBackColor = false;
			this.baniIncasatiButton.Click += new System.EventHandler(this.baniIncasatiButton_Click);
			// 
			// Agentie_Turism
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::Proiect.Properties.Resources.Capri2;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1500, 720);
			this.Controls.Add(this.baniIncasatiButton);
			this.Controls.Add(this.tranzactiiDataGridView);
			this.Controls.Add(this.menuStrip);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			this.MainMenuStrip = this.menuStrip;
			this.Name = "Agentie_Turism";
			this.Text = "Agentie Turism";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.menuStrip.ResumeLayout(false);
			this.menuStrip.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.tranzactiiDataGridView)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem modificareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stergeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salveazaToolStripMenuItem;
        private System.Windows.Forms.DataGridView tranzactiiDataGridView;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
		private System.Windows.Forms.SaveFileDialog txtSaveFileDialog;
		private System.Windows.Forms.Button baniIncasatiButton;
		private System.Windows.Forms.ToolStripMenuItem txtToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem binarToolStripMenuItem;
	}
}

