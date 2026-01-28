using Proiect.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect
{
    public partial class UpdateTranzactieForm : Form
    {
        Tranzactie t;
        public UpdateTranzactieForm(Tranzactie tranzactie)
        {
            InitializeComponent();
            t = tranzactie;
            numeTextBox.Text = t.TuristNume;
            prenumeTextBox.Text = t.TuristPrenume;
            varstaNumericUpDown.Value = t.TuristVarsta;
            numeServiciuTextBox.Text = t.ServiciuNume;
            pretNumericUpDown.Value = (decimal)t.ServiciuPret;
            if (t.statusPlata.Contains("Platita"))
            {
                statusPlataComboBox.SelectedIndex = 0;
                avansNumericUpDown.Visible = false;
                avansLabel.Visible = false;
            }

            else
            {
                statusPlataComboBox.SelectedIndex = 1;
                avansNumericUpDown.Visible = true;
				avansLabel.Visible = true;
                avansNumericUpDown.Value = Convert.ToDecimal(t.statusPlata.Substring(6, t.statusPlata.Length - 7));
				// ultima parte reprezinta cifrele de dupa "Avans ", fie ca e o singura cifra (1%-9%), fie ca sunt doua(10%-99%)

			}
			tipPlataTextBox.Text = t.tipPlata;
        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            if (numeTextBox.Text.Length > 0 && prenumeTextBox.Text.Length > 0 && varstaNumericUpDown.Value != 0 && numeServiciuTextBox.Text.Length > 0 && pretNumericUpDown.Value > 0
                &&(statusPlataComboBox.SelectedIndex==0 || statusPlataComboBox.SelectedIndex==1))
            {
                t.Turist.Nume = numeTextBox.Text;
                t.Turist.Prenume = prenumeTextBox.Text;
                t.Turist.Varsta = (int)varstaNumericUpDown.Value;

                t.Serviciu.Nume = numeServiciuTextBox.Text;
                t.Serviciu.Pret = (double)pretNumericUpDown.Value;
                if (statusPlataComboBox.SelectedIndex == 0)
                {
                    t.statusPlata = "Platita Integral";
                }
                else
                {
                    t.statusPlata = "Avans " + avansNumericUpDown.Value.ToString() + "";
                }
                t.tipPlata = tipPlataTextBox.Text;
                Database.Update(t);
                Close();
            }
            else MessageBox.Show("Nu ai completat toate datele!", "Eroare adaugare", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		private void statusPlataComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (statusPlataComboBox.SelectedItem.ToString() == "Avans")
			{
				avansLabel.Visible = true;
				avansNumericUpDown.Visible = true;
			}
			else
			{
				avansNumericUpDown.Visible = false;
				avansLabel.Visible = false;
			}
		}
	}
}
