using Proiect.DataBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect
{
    public partial class Agentie_Turism : Form
    {
        public Agentie_Turism()
        {
            InitializeComponent();
			tranzactiiDataGridView.AutoGenerateColumns = false;
			try
            { tranzactiiDataGridView.DataSource = Database.GetInfoFromDB(); } 
            catch (Exception ex) { MessageBox.Show("Eroare la conectarea la baza de date \n" + ex.Message); }
            AddTextBoxColumn("Id", "Id Tranzactie", isVisible: false);
            AddTextBoxColumn("TuristNume", "Nume");
            AddTextBoxColumn("TuristPrenume", "Prenume");
            AddTextBoxColumn("TuristVarsta", "Varsta");
            AddTextBoxColumn("ServiciuNume", "Serviciu",width: 220);
            AddTextBoxColumn("ServiciuPret", "Pret");
            AddTextBoxColumn("statusPlata", "Status Plata");
            AddTextBoxColumn("tipPlata", "Metoda Plata",120);

		}


		private void AddTextBoxColumn(string propertyName, string headerText, int width = 100, bool isVisible = true)
		{
			var column = new DataGridViewTextBoxColumn();
			column.DataPropertyName = propertyName;
			column.HeaderText = headerText;
			column.Width = width;
			column.Name = propertyName;
			column.Visible = isVisible;
			tranzactiiDataGridView.Columns.Add(column);
		}





		private void adaugaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdaugaTranzactieForm addTranzactie = new AdaugaTranzactieForm();
            addTranzactie.ShowDialog();
            tranzactiiDataGridView.DataSource = null;
            tranzactiiDataGridView.DataSource = Database.GetInfoFromDB();

		}
        
        private void stergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tranzactiiDataGridView.SelectedRows.Count == 1)
            {
                if (DialogResult.Yes == MessageBox.Show("Sigur vrei sa stergi tranzactia?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
                {
					var tranzactie = tranzactiiDataGridView.SelectedRows[0].DataBoundItem as Tranzactie;
                    if (tranzactie != null)
                    {
                        Database.Delete(tranzactie.Id);

                        tranzactiiDataGridView.DataSource = null;
                        tranzactiiDataGridView.DataSource = Database.GetInfoFromDB();
                    }

				}
            }
            else if (tranzactiiDataGridView.SelectedRows.Count > 1)
                MessageBox.Show("Ai selectat prea multe tranzactii!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            else MessageBox.Show("Nu este selectata nicio tranzactie", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tranzactiiDataGridView.SelectedRows.Count == 1)
            {
                    var t = tranzactiiDataGridView.SelectedRows[0].DataBoundItem as Tranzactie;
                    var updateForm = new UpdateTranzactieForm(t);
                    updateForm.ShowDialog();
                    tranzactiiDataGridView.DataSource = null;
				    tranzactiiDataGridView.DataSource = Database.GetInfoFromDB();
			}
            else if (tranzactiiDataGridView.SelectedRows.Count > 1)
                MessageBox.Show("Ai selectat prea multe tranzactii!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            else MessageBox.Show("Nu este selectata nicio tranzactie", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

		

		private bool sortAscending = true;
		private void tranzactiiDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			string coloana = tranzactiiDataGridView.Columns[e.ColumnIndex].DataPropertyName;

			var sorted = sortAscending
			? Database.Tranzactii.OrderBy(t => t.GetType().GetProperty(coloana)?.GetValue(t)).ToList()
			: Database.Tranzactii.OrderByDescending(t => t.GetType().GetProperty(coloana)?.GetValue(t)).ToList();
            //daca sortedAscending=true (la prima rulare a programului e default true), iar daca apesi o data sa se sorteze, se schimba in false, si tot asa.
            //sorteaza in functie de coloana selectata, care se verifica daca e null, si apoi transforma totul intr-o noua lista ordonata care se afiseaza in data grid view.

			sortAscending = !sortAscending; 
			tranzactiiDataGridView.DataSource = null;
			tranzactiiDataGridView.DataSource = sorted;
		}

        private void baniIncasatiButton_Click(object sender, EventArgs e)
        {
            double suma = 0;
            if (tranzactiiDataGridView.SelectedRows.Count > 0)
                foreach (DataGridViewRow row in tranzactiiDataGridView.SelectedRows)
                {
                    var item = row.DataBoundItem as Tranzactie;
                    suma += (item.statusPlata.Contains("Integral")) ? item.ServiciuPret : item.ServiciuPret *
                        Double.Parse((item.statusPlata.Substring(6, item.statusPlata.Length - 7)))/100;
					// ultima parte reprezinta cifrele de dupa "Avans ", fie ca e o singura cifra (1%-9%), fie ca sunt doua(10%-99%), apoi impartita la 100 ca sa fie de forma
                    //[0.01 , 0.99]

				}
			else MessageBox.Show("Nu ai selectat niciun turist!", "Info Incasare", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (suma > 0)
                MessageBox.Show($"Suma totala incasata de la turistii selectati este {suma} lei ", "Info Incasare", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

		private void txtToolStripMenuItem_Click(object sender, EventArgs e)
		{
			txtSaveFileDialog.Filter = "Fisiere txt (*.txt)|*.txt";
			txtSaveFileDialog.Title = "Salveaza fisierul";
			txtSaveFileDialog.FileName = "export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

			if (txtSaveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string caleFisier = txtSaveFileDialog.FileName;
				Database.SalvareTxt(caleFisier);
				DialogResult rezultat = MessageBox.Show("Fisierul a fost salvat cu succes!\nVrei sa copiezi calea fisierului?\n",
					"Salvare reusita", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (rezultat == DialogResult.Yes)
				{
					Clipboard.SetText(caleFisier);
					MessageBox.Show("Calea fisierului a fost copiata in clipboard!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}

			}
		}

        private void binarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formatter = new BinaryFormatter();
            txtSaveFileDialog.Filter = "Fisiere binare (*.bin)|*.bin";
            txtSaveFileDialog.Title = "Salveaza fisierul";
            txtSaveFileDialog.FileName = "export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bin";
            if (txtSaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string caleFisier = txtSaveFileDialog.FileName;
                using(var File= new FileStream(caleFisier,FileMode.OpenOrCreate))
                     formatter.Serialize(File,Database.Tranzactii);
				DialogResult rezultat = MessageBox.Show("Fisierul a fost salvat cu succes!\nVrei sa copiezi calea fisierului?\n",
					"Salvare reusita", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (rezultat == DialogResult.Yes)
				{
					Clipboard.SetText(caleFisier);
					MessageBox.Show("Calea fisierului a fost copiata in clipboard!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
        }
	}
}
