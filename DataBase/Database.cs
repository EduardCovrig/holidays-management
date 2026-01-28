using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Proiect.DataBase
{
	internal static class Database
	{
		public static List<Tranzactie> Tranzactii = new List<Tranzactie>();

		public static string connectionString=$@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "BazadeDate.mdf")};Integrated Security=True;Connect Timeout=30";


		public static List<Tranzactie> GetInfoFromDB() //PRELUARE DATE DIN BAZA DE DATE
		{
			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();
				using (var command = new SqlCommand(@"SELECT t.Id_Tranzactie, t.Status_Plata, t.Tip_Plata, 
						tur.Id_Turist, tur.Nume, tur.Prenume, tur.Varsta,
						s.Id_Serviciu, s.Nume_Serviciu, s.Pret_Serviciu
					  FROM Tranzactii t, Turisti tur, Servicii s
					  WHERE t.Id_Turist = tur.Id_Turist AND t.Id_Serviciu = s.Id_Serviciu", connection))
				{
					var reader = command.ExecuteReader();
					Tranzactii = new List<Tranzactie>();
					while (reader.Read())
					{
						{
							var tranzactie = new Tranzactie();

							tranzactie.Id = Guid.Parse(reader["id_tranzactie"].ToString());
							tranzactie.statusPlata = reader["status_plata"].ToString();
							tranzactie.tipPlata = reader["Tip_plata"].ToString();


							tranzactie.Turist = new Turist();
							tranzactie.Turist.Id = Guid.Parse(reader["Id_Turist"].ToString());
							tranzactie.Turist.Nume = reader["Nume"].ToString();
							tranzactie.Turist.Prenume = reader["Prenume"].ToString();
							tranzactie.Turist.Varsta = Int32.Parse(reader["Varsta"].ToString());


							tranzactie.Serviciu = new Serviciu();
							tranzactie.Serviciu.Id = Guid.Parse(reader["Id_Serviciu"].ToString());
							tranzactie.Serviciu.Nume = reader["Nume_serviciu"].ToString();
							tranzactie.Serviciu.Pret = Double.Parse(reader["Pret_Serviciu"].ToString());
							Tranzactii.Add(tranzactie);
						}
					}
					connection.Close();
					return Tranzactii;
				}

			}

		}
		public static void Add(Tranzactie t) // CAND SE ADAUGA DATE PRIN BUTON
		{
			Tranzactii.Add(t);
			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();

				using (var cmdTurist = new SqlCommand(
				"INSERT INTO Turisti (Id_Turist, Nume, Prenume, Varsta) VALUES (@Id, @Nume, @Prenume, @Varsta);", connection))
				{
					cmdTurist.Parameters.AddWithValue("@Id", t.Turist.Id);
					cmdTurist.Parameters.AddWithValue("@Nume", t.Turist.Nume);
					cmdTurist.Parameters.AddWithValue("@Prenume", t.Turist.Prenume);
					cmdTurist.Parameters.AddWithValue("@Varsta", t.Turist.Varsta);
					cmdTurist.ExecuteNonQuery();
				}
				using (var cmdServiciu = new SqlCommand(
				"INSERT INTO Servicii (Id_Serviciu, Nume_Serviciu, Pret_Serviciu) VALUES (@Id, @Nume, @Pret);", connection))
				{
					cmdServiciu.Parameters.AddWithValue("@Id", t.Serviciu.Id);
					cmdServiciu.Parameters.AddWithValue("@Nume", t.Serviciu.Nume);
					cmdServiciu.Parameters.AddWithValue("@Pret", t.Serviciu.Pret);
					cmdServiciu.ExecuteNonQuery();
				}

				using (var cmdTranzactie = new SqlCommand(
				"INSERT INTO Tranzactii (Id_Tranzactie, Id_Turist, Id_Serviciu, Status_Plata, Tip_Plata) " +
				"VALUES (@Id_Tranzactie, @Id_Turist, @Id_Serviciu, @Status_Plata, @Tip_Plata);", connection))
				{
					cmdTranzactie.Parameters.AddWithValue("@Id_Tranzactie", t.Id);
					cmdTranzactie.Parameters.AddWithValue("@Id_Turist", t.Turist.Id);
					cmdTranzactie.Parameters.AddWithValue("@Id_Serviciu", t.Serviciu.Id);
					cmdTranzactie.Parameters.AddWithValue("@Status_Plata", t.statusPlata);
					cmdTranzactie.Parameters.AddWithValue("@Tip_Plata", t.tipPlata);
					cmdTranzactie.ExecuteNonQuery();
				}
				connection.Close();
			}

			MessageBox.Show("Tranzactia a fost adaugata cu succes!", "Info Tranzactie");
		}

		public static void Update(Tranzactie t) //CAND SE ACTUALIZEAZA DATE PRIN BUTON
		{
			
			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();



				using (var updateTurist = new SqlCommand("UPDATE Turisti SET " +
					 "Nume = @Nume, " +
					 "Prenume = @Prenume, " +
					 "Varsta = @Varsta " +
					 "WHERE Id_Turist = @Id_Turist;", connection))
				{
					updateTurist.Parameters.AddWithValue("@Id_Turist", t.Turist.Id);
					updateTurist.Parameters.AddWithValue("@Nume", t.Turist.Nume);
					updateTurist.Parameters.AddWithValue("@Prenume", t.Turist.Prenume);
					updateTurist.Parameters.AddWithValue("@Varsta", t.Turist.Varsta);
					updateTurist.ExecuteNonQuery();
				}

				using (var updateServiciu = new SqlCommand("UPDATE Servicii SET " +
					 "Nume_Serviciu = @Nume_Serviciu, " +
					 "Pret_Serviciu = @Pret_Serviciu " +
					 "WHERE Id_Serviciu = @Id_Serviciu;", connection))
				{
					updateServiciu.Parameters.AddWithValue("@Id_Serviciu", t.Serviciu.Id);
					updateServiciu.Parameters.AddWithValue("@Nume_Serviciu", t.Serviciu.Nume);
					updateServiciu.Parameters.AddWithValue("@Pret_Serviciu", t.Serviciu.Pret);
					updateServiciu.ExecuteNonQuery();
				}

				using (var update = new SqlCommand("UPDATE Tranzactii SET " +
					 "Id_Turist = @Id_Turist, " +
					 "Id_Serviciu = @Id_Serviciu, " +
					 "Status_Plata = @Status_Plata, " +
					 "Tip_Plata = @Tip_Plata " +
					 "WHERE Id_Tranzactie = @Id_Tranzactie;", connection))
				{
					update.Parameters.AddWithValue("@Id_Tranzactie", t.Id);
					update.Parameters.AddWithValue("@Id_Turist", t.Turist.Id);
					update.Parameters.AddWithValue("@Id_Serviciu", t.Serviciu.Id);
					if (t.statusPlata.Contains("Avans") && !t.statusPlata.Contains("%"))
					{
						t.statusPlata += "%"; 
					}
					update.Parameters.AddWithValue("@Status_Plata", t.statusPlata);
					update.Parameters.AddWithValue("@Tip_Plata", t.tipPlata);

					update.ExecuteNonQuery();

				}
			}

			MessageBox.Show("Tranzactia a fost actualizata cu succes!", "Info Tranzactie");
		}

		public static void Delete(Guid tranzactieId) //CAND SE STERG DATE PRIN BUTON
		{

			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();

				using (var deleteTranzactie = new SqlCommand("DELETE FROM Tranzactii WHERE Id_Tranzactie = @Id_Tranzactie", connection))
				{
					deleteTranzactie.Parameters.AddWithValue("@Id_Tranzactie", tranzactieId);
					deleteTranzactie.ExecuteNonQuery();
				}

				using (var deleteTurist = new SqlCommand("DELETE FROM Turisti WHERE Id_Turist = (SELECT Id_Turist FROM Tranzactii WHERE Id_Tranzactie = @Id_Tranzactie)", connection))
				{
					deleteTurist.Parameters.AddWithValue("@Id_Tranzactie", tranzactieId);
					deleteTurist.ExecuteNonQuery();
				}

				using (var deleteServiciu = new SqlCommand("DELETE FROM Servicii WHERE Id_Serviciu = (SELECT Id_Serviciu FROM Tranzactii WHERE Id_Tranzactie = @Id_Tranzactie)", connection))
				{
					deleteServiciu.Parameters.AddWithValue("@Id_Tranzactie", tranzactieId);
					deleteServiciu.ExecuteNonQuery();
				}
				connection.Close();
			}
			MessageBox.Show("Tranzactia a fost stearsa cu succes!", "Info Tranzactie");
		}

		public static void SalvareTxt(string file) // GENERARE FISIER .TXT CU BUTON
		{

			using (var connection = new SqlConnection(connectionString))
			{
				connection.Open();
				using (var command = new SqlCommand(@"SELECT t.Id_Tranzactie, t.Status_Plata, t.Tip_Plata, 
                                                tur.Id_Turist, tur.Nume, tur.Prenume, tur.Varsta,
                                                s.Id_Serviciu, s.Nume_Serviciu, s.Pret_Serviciu
                                              FROM Tranzactii t, Turisti tur, Servicii s
                                              WHERE t.Id_Turist = tur.Id_Turist AND t.Id_Serviciu = s.Id_Serviciu", connection))
				{
					var reader = command.ExecuteReader();

					using (var writer = new System.IO.StreamWriter(file))
					{
						while (reader.Read())
						{
							string nume = reader["Nume"].ToString();
							string prenume = reader["Prenume"].ToString();
							int varsta = Int32.Parse(reader["Varsta"].ToString());
							string serviciu = reader["Nume_serviciu"].ToString();
							double pret = Double.Parse(reader["Pret_Serviciu"].ToString());
							string statusPlata = reader["Status_Plata"].ToString();
							string metodaPlata = reader["Tip_Plata"].ToString();

							writer.WriteLine($"{nume}, {prenume}, {varsta}, {serviciu}, {pret}, {statusPlata}, {metodaPlata}");
						}
					}
				}
				connection.Close();
			} 
		}

	}
}
