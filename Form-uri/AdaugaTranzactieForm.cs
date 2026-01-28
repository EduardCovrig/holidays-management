using Proiect.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect
{
    public partial class AdaugaTranzactieForm : Form
    {
        private Tranzactie t;
        public AdaugaTranzactieForm()
        {
            InitializeComponent();
            t = new Tranzactie();
            avansNumericUpDown.Visible = false;
            avansLabel.Visible = false;
        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            if (numeTextBox.Text.Length > 0 && prenumeTextBox.Text.Length > 0 && varstaNumericUpDown.Value != 0 && numeServiciuTextBox.Text.Length > 0 && pretNumericUpDown.Value > 0
				&& (statusPlataComboBox.SelectedIndex == 0 || statusPlataComboBox.SelectedIndex == 1))
            {
                t.Id = Guid.NewGuid();
                t.Turist = new Turist
                {
                    Id = Guid.NewGuid(),
                    Nume = numeTextBox.Text,
                    Prenume = prenumeTextBox.Text,
                    Varsta = (int)varstaNumericUpDown.Value,
                };
                t.Serviciu = new Serviciu
                {
                    Id = Guid.NewGuid(),
                    Nume = numeServiciuTextBox.Text,
                    Pret = (double)pretNumericUpDown.Value,
                };
                if (statusPlataComboBox.SelectedItem.ToString() == "Avans")
                    t.statusPlata = "Avans " + avansNumericUpDown.Value.ToString() + "%";
                else t.statusPlata = "Platita Integral";
                t.tipPlata = tipPlataTextBox.Text;

                Database.Add(t);
                Close();
            }
            else MessageBox.Show("Nu ai completat toate datele!", "Eroare adaugare", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);


        }

        private void statusPlataComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(statusPlataComboBox.SelectedItem.ToString()=="Avans")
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
