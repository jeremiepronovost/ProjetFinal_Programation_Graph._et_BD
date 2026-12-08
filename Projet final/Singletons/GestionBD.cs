using Microsoft.WindowsAppSDK.Runtime.Packages;
using MySql.Data.MySqlClient;
using Projet_final.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Threading.Tasks;
using System.Text;

namespace Projet_final.Singletons
{
    internal class GestionBD
    {
        private static GestionBD instance;

        public ObservableCollection<Seance> listeSeances;
        public ObservableCollection<Inscription> listeInscriptions;
        public ObservableCollection<Categorie> listeCategories;
        public ObservableCollection<Administrateur> listeAdministrateurs;
        public ObservableCollection<Adherent> listeAdherents;
        public ObservableCollection<Activite> listeActivites;
        public ObservableCollection<SeanceActivite> listeInscriptionsSeancesAdherent;


        public event PropertyChangedEventHandler PropertyChanged;

        private GestionBD()
        {
            listeSeances = new ObservableCollection<Seance>();
            listeInscriptions = new ObservableCollection<Inscription>();
            listeCategories = new ObservableCollection<Categorie>();
            listeAdministrateurs = new ObservableCollection<Administrateur>();
            listeAdherents = new ObservableCollection<Adherent>();
            listeActivites = new ObservableCollection<Activite>();
            listeInscriptionsSeancesAdherent = new ObservableCollection<SeanceActivite>();
        }

        string connectionString = "Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq24;Uid=2394245;Pwd=2394245;";

        public static GestionBD GetInstance()
        {
            if (instance == null)
            {
                instance = new GestionBD();
            }
            return instance;
        }

        private static int LireInt(MySqlDataReader r, string colonne)
        {
            int i = r.GetOrdinal(colonne);
            return r.IsDBNull(i) ? -1 : r.GetInt32(i);
        }

        private static string LireString(MySqlDataReader r, string colonne)
        {
            int i = r.GetOrdinal(colonne);
            return r.IsDBNull(i) ? "" : r.GetString(i);
        }

        public void chargerListeActivites()
        {

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();


            commande.Connection = con;
            commande.CommandType = CommandType.StoredProcedure;
            commande.CommandText = "liste_activites_note_moyenne";
            con.Open();
            using var r = commande.ExecuteReader();
            listeActivites.Clear();
            while (r.Read())
            {
                int idActivite = r.GetInt32("id_activite");
                string nomActivite = r.GetString("nom_activite");
                double coutOrganisation = r.GetDouble("cout_organisation");
                double prixVente = r.GetDouble("prix_vente");
                int idCategorie = r.GetInt32("id_categorie");
                string urlImg = r.GetString("url_img_activite");
                string nomCategorie = r.GetString("nom_categorie");
                double noteMoyenne = r.GetDouble("moyenne_notes");

                Activite a = new Activite
                {
                    IdActivite = idActivite,
                    NomActivite = nomActivite,
                    CoutOrganisation = coutOrganisation,
                    PrixVente = prixVente,
                    IdCategorie = idCategorie,
                    UrlImgActivite = urlImg,
                    NomCategorie = nomCategorie,
                    NoteMoyenne = noteMoyenne,
                };
                listeActivites.Add(a);
            }
        }

        public void chargerListeCategories()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM categorie";

            con.Open();
            using var r = commande.ExecuteReader();

            listeCategories.Clear();

            while (r.Read())
            {
                int idCategorie = r.GetInt32("id_categorie");
                string nomCategorie = r.GetString("nom_categorie");

                Categorie c = new Categorie
                {
                    IdCategorie = idCategorie,
                    NomCategorie = nomCategorie
                };

                listeCategories.Add(c);
            }
        }

        public void chargerListeSeances()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM seance";

            con.Open();
            using var r = commande.ExecuteReader();

            listeSeances.Clear();

            while (r.Read())
            {
                int idSeance = r.GetInt32("id_seance");
                DateTime dateSeance = r.GetDateTime("date_seance");
                TimeOnly heureDebut = TimeOnly.FromTimeSpan(r.GetTimeSpan("heure_debut"));
                TimeOnly heureFin = TimeOnly.FromTimeSpan(r.GetTimeSpan("heure_fin"));
                int placesMax = r.GetInt32("places_max");
                int placesOccupees = r.GetInt32("places_occupees");
                int idActivite = r.GetInt32("id_activite");

                Seance s = new Seance
                {
                    IdSeance = idSeance,
                    DateSeance = dateSeance,
                    HeureDebut = heureDebut,
                    HeureFin = heureFin,
                    PlacesMax = placesMax,
                    PlacesOccupees = placesOccupees,
                    IdActivite = idActivite
                };

                listeSeances.Add(s);
            }
        }

        public void chargerListeSeancesActivite(int idActiviteRecherchee)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM seance WHERE id_activite = @idActivite";
            commande.Parameters.AddWithValue("@idActivite", idActiviteRecherchee);

            con.Open();
            using var r = commande.ExecuteReader();

            listeSeances.Clear();

            while (r.Read())
            {
                int idSeance = r.GetInt32("id_seance");
                DateTime dateSeance = r.GetDateTime("date_seance");
                TimeOnly heureDebut = TimeOnly.FromTimeSpan(r.GetTimeSpan("heure_debut"));
                TimeOnly heureFin = TimeOnly.FromTimeSpan(r.GetTimeSpan("heure_fin"));
                int placesMax = r.GetInt32("places_max");
                int placesOccupees = r.GetInt32("places_occupees");
                int idActivite = r.GetInt32("id_activite");

                Seance s = new Seance
                {
                    IdSeance = idSeance,
                    DateSeance = dateSeance,
                    HeureDebut = heureDebut,
                    HeureFin = heureFin,
                    PlacesMax = placesMax,
                    PlacesOccupees = placesOccupees,
                    IdActivite = idActivite
                };

                listeSeances.Add(s);
            }
        }




        public void chargerListeAdherents()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM adherent";

            con.Open();
            using var r = commande.ExecuteReader();

            listeAdherents.Clear();

            while (r.Read())
            {
                string numeroAdherent = r.GetString("numero_adherent");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");
                string adresse = r.GetString("adresse");
                DateTime dateNaissance = r.GetDateTime("date_naissance");
                int age = r.GetInt32("age");

                Adherent a = new Adherent
                {
                    Numero_Adherent = numeroAdherent,
                    Nom = nom,
                    Prenom = prenom,
                    Adresse = adresse,
                    Date_Naissance = dateNaissance,
                    Age = age
                };

                listeAdherents.Add(a);
            }
        }

        public void chargerListeInscriptions()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT * FROM inscription";

            con.Open();
            using var r = commande.ExecuteReader();

            listeInscriptions.Clear();

            while (r.Read())
            {
                string numeroAdherent = r.GetString("numero_adherent");
                int idSeance = r.GetInt32("id_seance");
                int noteAppreciation = r.GetInt32("note_appreciation");

                Inscription i = new Inscription
                {
                    Numero_adherent = numeroAdherent,
                    Id_Seance = idSeance,
                    Note_Appreciation = noteAppreciation
                };

                listeInscriptions.Add(i);
            }
        }

        public void chargerListeInscriptionsAdherent(string numeroAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            
            commande.CommandType = CommandType.StoredProcedure;
            commande.CommandText = "Affiche_seance_adherent";

            commande.Parameters.AddWithValue("@numero", numeroAdherent);

            con.Open();
            using var r = commande.ExecuteReader();

            listeInscriptionsSeancesAdherent.Clear();

            while (r.Read())
            {
                SeanceActivite i = new SeanceActivite
                {
                    IdActivite = r.GetInt32("id_activite"),
                    IdSeance = r.GetInt32("id_seance"),
                    NomActivite = r.GetString("nom_activite"),
                    DateSeance = r.GetDateTime("date_seance"),
                    HeureDebut = TimeOnly.FromTimeSpan(r.GetTimeSpan("heure_debut")),
                    HeureFin = TimeOnly.FromTimeSpan(r.GetTimeSpan("heure_fin")),
                    PlacesMax = r.GetInt32("places_max"),
                    PlacesOccupees = r.GetInt32("places_occupees"),
                    PrixVente = r.GetDouble("prix_vente"),
                    UrlImgActivite = LireString(r, "url_img_activite"),
                    NomCategorie = LireString(r, "nom_categorie"),
                    NoteAppreciation = LireInt(r, "note_appreciation")
                };

                listeInscriptionsSeancesAdherent.Add(i);
            }
        }

        // Recherche d'un adhérent lors de la connexion.
        public Adherent rechercherAdherent(string numeroAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"SELECT * FROM adherent
                             WHERE numero_adherent = @numeroAdherent";

            commande.Parameters.AddWithValue("@numeroAdherent", numeroAdherent);

            con.Open();

            using var r = commande.ExecuteReader();

            if (r.Read())
            {
                Adherent a = new Adherent
                {
                    Numero_Adherent = r.GetString("numero_adherent"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    Date_Naissance = r.GetDateTime("date_naissance"),
                    Age = r.GetInt32("age")
                };

                return a;
            }

            return null;
        }

        // Recherche d'un administrateur lors de la connexion.
        public Administrateur rechercherAdministrateur(
            string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"SELECT id_administrateur, nom_utilisateur
                             FROM administrateur
                             WHERE nom_utilisateur = @nomUtilisateur
                             AND BINARY mot_de_passe = @motDePasse";

            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("@motDePasse", motDePasse);

            con.Open();

            using var r = commande.ExecuteReader();

            if (r.Read())
            {
                Administrateur a = new Administrateur
                {
                    Id_Administrateur = r.GetInt32("id_administrateur"),
                    Nom_Utilisateur = r.GetString("nom_utilisateur")
                };

                return a;
            }

            return null;
        }

        // AJOUT D'UN ADHERENT
        public void ajouterAdherent(Adherent a)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"INSERT INTO adherent
        (nom, prenom, adresse, date_naissance)
        VALUES (@nom, @prenom, @adresse, @dateNaissance)";

            commande.Parameters.AddWithValue("@nom", a.Nom);
            commande.Parameters.AddWithValue("@prenom", a.Prenom);
            commande.Parameters.AddWithValue("@adresse", a.Adresse);
            commande.Parameters.AddWithValue("@dateNaissance", a.Date_Naissance.Date);

            con.Open();
            commande.ExecuteNonQuery();
        }

        // MODIFICATION D'UN ADHERENT
        public void modifierAdherent(Adherent a)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"UPDATE adherent
        SET nom = @nom,
            prenom = @prenom,
            adresse = @adresse,
            date_naissance = @dateNaissance,
            age = TIMESTAMPDIFF(YEAR, @dateNaissance, CURDATE())
        WHERE numero_adherent = @numeroAdherent";

            commande.Parameters.AddWithValue("@nom", a.Nom);
            commande.Parameters.AddWithValue("@prenom", a.Prenom);
            commande.Parameters.AddWithValue("@adresse", a.Adresse);
            commande.Parameters.AddWithValue("@dateNaissance", a.Date_Naissance.Date);
            commande.Parameters.AddWithValue("@numeroAdherent", a.Numero_Adherent);

            con.Open();
            commande.ExecuteNonQuery();
        }

        // RECUPERATION DES INSCRIPTIONS D'UN ADHERENT
        public ObservableCollection<DetailInscription>
            rechercherInscriptionsAdherent(string numeroAdherent)
        {
            ObservableCollection<DetailInscription> inscriptions =
                new ObservableCollection<DetailInscription>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT s.id_seance, a.nom_activite,
               s.date_seance, s.heure_debut,
               s.heure_fin, i.note_appreciation
        FROM inscription i
        INNER JOIN seance s ON i.id_seance = s.id_seance
        INNER JOIN activite a ON s.id_activite = a.id_activite
        WHERE i.numero_adherent = @numeroAdherent
        ORDER BY s.date_seance, s.heure_debut";

            commande.Parameters.AddWithValue(
                "@numeroAdherent", numeroAdherent);

            con.Open();

            using var r = commande.ExecuteReader();

            while (r.Read())
            {
                DetailInscription inscription = new DetailInscription
                {
                    IdSeance = r.GetInt32("id_seance"),

                    NomActivite = r.GetString("nom_activite"),

                    DateSeance = r.GetDateTime("date_seance"),

                    HeureDebut = TimeOnly.FromTimeSpan(
                        r.GetTimeSpan("heure_debut")),

                    HeureFin = TimeOnly.FromTimeSpan(
                        r.GetTimeSpan("heure_fin")),

                    // Une inscription peut ne pas encore avoir de note.
                    NoteAppreciation = r.IsDBNull(
                        r.GetOrdinal("note_appreciation"))
                        ? null : r.GetInt32("note_appreciation")
                };

                inscriptions.Add(inscription);
            }

            return inscriptions;
        }

        // SUPPRESSION D'UN ADHERENT
        public void supprimerAdherent(string numeroAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);

            con.Open();

            // La transaction permet d'annuler toutes les opérations
            // si une erreur survient pendant la suppression.
            using MySqlTransaction transaction = con.BeginTransaction();

            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.Transaction = transaction;

            try
            {
                List<int> idSeances = new List<int>();

                // Récupération des séances auxquelles l'adhérent est inscrit.
                commande.CommandText = @"SELECT id_seance FROM inscription
            WHERE numero_adherent = @numeroAdherent";

                commande.Parameters.AddWithValue("@numeroAdherent", numeroAdherent);

                using (var r = commande.ExecuteReader())
                {
                    while (r.Read())
                    {
                        idSeances.Add(r.GetInt32("id_seance"));
                    }
                }

                // Suppression des inscriptions.
                commande.CommandText = @"DELETE FROM inscription
            WHERE numero_adherent = @numeroAdherent";

                commande.ExecuteNonQuery();

                // Suppression de l'adhérent.
                commande.CommandText = @"DELETE FROM adherent
            WHERE numero_adherent = @numeroAdherent";

                if (commande.ExecuteNonQuery() == 0)
                {
                    throw new Exception("Cet adhérent n'existe plus.");
                }

                // Actualisation des places occupées des séances concernées.
                foreach (int idSeance in idSeances)
                {
                    commande.Parameters.Clear();

                    commande.CommandText = @"UPDATE seance
                SET places_occupees = (
                    SELECT COUNT(*) FROM inscription
                    WHERE id_seance = @idSeance
                )
                WHERE id_seance = @idSeance";

                    commande.Parameters.AddWithValue("@idSeance", idSeance);

                    commande.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // AJOUT D'UNE CATEGORIE
        public void ajouterCategorie(Categorie c)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"INSERT INTO categorie (nom_categorie)
                             VALUES (@nomCategorie)";

            commande.Parameters.AddWithValue("@nomCategorie", c.NomCategorie);

            con.Open();
            commande.ExecuteNonQuery();
        }

        // MODIFICATION D'UNE CATEGORIE
        public void modifierCategorie(Categorie c)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"UPDATE categorie
                             SET nom_categorie = @nomCategorie
                             WHERE id_categorie = @idCategorie";

            commande.Parameters.AddWithValue("@nomCategorie", c.NomCategorie);
            commande.Parameters.AddWithValue("@idCategorie", c.IdCategorie);

            con.Open();
            commande.ExecuteNonQuery();
        }

        // SUPPRESSION D'UNE CATEGORIE
        public void supprimerCategorie(int idCategorie)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            // Vérification des activités associées à la catégorie.
            commande.CommandText = @"SELECT COUNT(*) FROM activite
                             WHERE id_categorie = @idCategorie";

            commande.Parameters.AddWithValue("@idCategorie", idCategorie);

            con.Open();

            int nombreActivites = Convert.ToInt32(commande.ExecuteScalar());

            if (nombreActivites > 0)
            {
                throw new Exception(
                    "Impossible de supprimer cette catégorie : des activités y sont associées.");
            }

            commande.CommandText = @"DELETE FROM categorie
                             WHERE id_categorie = @idCategorie";

            if (commande.ExecuteNonQuery() == 0)
            {
                throw new Exception("Cette catégorie n'existe plus.");
            }
        }

        // AJOUT D'UNE ACTIVITE
        public void ajouterActivite(Activite a)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"INSERT INTO activite
        (nom_activite, cout_organisation, prix_vente,
         id_categorie, url_img_activite)
        VALUES
        (@nomActivite, @coutOrganisation, @prixVente,
         @idCategorie, @urlImgActivite)";

            commande.Parameters.AddWithValue("@nomActivite", a.NomActivite);
            commande.Parameters.AddWithValue("@coutOrganisation", a.CoutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", a.PrixVente);
            commande.Parameters.AddWithValue("@idCategorie", a.IdCategorie);
            commande.Parameters.AddWithValue("@urlImgActivite", a.UrlImgActivite);

            con.Open();
            commande.ExecuteNonQuery();
        }

        // MODIFICATION D'UNE ACTIVITE
        public void modifierActivite(Activite a)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"UPDATE activite
        SET nom_activite = @nomActivite,
            cout_organisation = @coutOrganisation,
            prix_vente = @prixVente,
            id_categorie = @idCategorie,
            url_img_activite = @urlImgActivite
        WHERE id_activite = @idActivite";

            commande.Parameters.AddWithValue("@nomActivite", a.NomActivite);
            commande.Parameters.AddWithValue("@coutOrganisation", a.CoutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", a.PrixVente);
            commande.Parameters.AddWithValue("@idCategorie", a.IdCategorie);
            commande.Parameters.AddWithValue("@urlImgActivite", a.UrlImgActivite);
            commande.Parameters.AddWithValue("@idActivite", a.IdActivite);

            con.Open();
            commande.ExecuteNonQuery();
        }

        public void SupprimerInscription(Adherent A, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "DELETE FROM inscription WHERE numero_adherent=@numeroAdherent AND id_seance=@idSeance";
            commande.Parameters.AddWithValue("@numeroAdherent", A.Numero_Adherent);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            con.Open();
            commande.ExecuteNonQuery();
        }

        // SUPPRESSION D'UNE ACTIVITE
        public void supprimerActivite(int idActivite)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"DELETE FROM activite
        WHERE id_activite = @idActivite
        AND NOT EXISTS (
            SELECT 1 FROM seance
            WHERE id_activite = @idActivite
        )";

            commande.Parameters.AddWithValue("@idActivite", idActivite);

            con.Open();

            if (commande.ExecuteNonQuery() == 0)
            {
                throw new Exception(
                    "Impossible de supprimer cette activité : " +
                    "elle possède encore des séances ou n'existe plus.");
            }
        }

        // AJOUT D'UNE SEANCE
        public void ajouterSeance(Seance s)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"INSERT INTO seance
        (date_seance, heure_debut, heure_fin,
         places_max, places_occupees, id_activite)
        VALUES
        (@dateSeance, @heureDebut, @heureFin,
         @placesMax, 0, @idActivite)";

            commande.Parameters.AddWithValue("@dateSeance", s.DateSeance.Date);
            commande.Parameters.AddWithValue("@heureDebut", s.HeureDebut.ToTimeSpan());
            commande.Parameters.AddWithValue("@heureFin", s.HeureFin.ToTimeSpan());
            commande.Parameters.AddWithValue("@placesMax", s.PlacesMax);
            commande.Parameters.AddWithValue("@idActivite", s.IdActivite);

            con.Open();
            commande.ExecuteNonQuery();
        }

        public void AjouterInscription(Adherent A, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "INSERT INTO inscription (numero_adherent, id_seance) VALUES (@numeroAdherent, @idSeance)";
            commande.Parameters.AddWithValue("@numeroAdherent", A.Numero_Adherent);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            con.Open();
            commande.ExecuteNonQuery();
        }

        public void NouvelleNoteInscription(Adherent A, int idSeance, int note)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "UPDATE inscription SET note_appreciation=@note WHERE numero_adherent=@numeroAdherent AND id_seance=@idSeance";
            commande.Parameters.AddWithValue("@numeroAdherent", A.Numero_Adherent);
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            commande.Parameters.AddWithValue("@note", note);

            con.Open();
            commande.ExecuteNonQuery();
        }



        public bool EstInscrit(string numeroAdherent, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM inscription WHERE numero_adherent=@numeroAdherent AND id_seance=@idSeance";
            commande.Parameters.AddWithValue("@numeroAdherent", numeroAdherent);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            con.Open();
            int count = Convert.ToInt32(commande.ExecuteScalar());
            return count > 0;
        }

        // MODIFICATION D'UNE SEANCE
        public void modifierSeance(Seance s)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"UPDATE seance
        SET date_seance = @dateSeance,
            heure_debut = @heureDebut,
            heure_fin = @heureFin,
            places_max = @placesMax
        WHERE id_seance = @idSeance
        AND places_occupees <= @placesMax";

            commande.Parameters.AddWithValue("@dateSeance", s.DateSeance.Date);
            commande.Parameters.AddWithValue("@heureDebut", s.HeureDebut.ToTimeSpan());
            commande.Parameters.AddWithValue("@heureFin", s.HeureFin.ToTimeSpan());
            commande.Parameters.AddWithValue("@placesMax", s.PlacesMax);
            commande.Parameters.AddWithValue("@idSeance", s.IdSeance);

            con.Open();

            if (commande.ExecuteNonQuery() == 0)
            {
                throw new Exception(
                    "Modification impossible : vérifiez que la séance existe " +
                    "et que sa capacité est suffisante.");
            }
        }

        // Supprimer une séance ne contenant aucune inscription. (debut de l'utilisation des procédures stockées)
        public async Task supprimerSeance(int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandType = CommandType.StoredProcedure;
            commande.CommandText = "p_supprimer_seance";

            commande.Parameters.AddWithValue("pIdSeance", idSeance);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
        }

        // Récupérer les adhérents inscrits à une séance ainsi que leurs notes.
        public async Task<ObservableCollection<ParticipantSeance>>
            rechercherParticipantsSeance(int idSeance)
        {
            ObservableCollection<ParticipantSeance> participants =
                new ObservableCollection<ParticipantSeance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandType = CommandType.StoredProcedure;
            commande.CommandText = "p_participants_seance";

            commande.Parameters.AddWithValue("pIdSeance", idSeance);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string numeroAdherent = r.GetString("numero_adherent");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");

                // Vérifier si une note a été attribuée.
                int? noteAppreciation = null;

                if (!r.IsDBNull(r.GetOrdinal("note_appreciation")))
                {
                    noteAppreciation = r.GetInt32("note_appreciation");
                }

                ParticipantSeance participant = new ParticipantSeance
                {
                    NumeroAdherent = numeroAdherent,
                    Nom = nom,
                    Prenom = prenom,
                    NoteAppreciation = noteAppreciation
                };

                participants.Add(participant);
            }

            return participants;
        }

        // Ajouter un nouvel administrateur.
        public async Task ajouterAdministrateur(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandType = CommandType.StoredProcedure;
            commande.CommandText = "p_ajout_administrateur";

            commande.Parameters.AddWithValue("pNomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("pMotDePasse", motDePasse);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
        }

        // RECUPERATION DES STATISTIQUES DU CENTRE
        public async Task<Statistiques> chargerStatistiques()
        {
            Statistiques statistiques = new Statistiques();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            await con.OpenAsync();


            // PARTICIPANTS AYANT LE PLUS DE SEANCES

            commande.CommandText = @"SELECT *
                             FROM participant_nombre_seances_max";

            using (var r = await commande.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    StatistiqueParticipant participant = new StatistiqueParticipant
                    {
                        NumeroAdherent = r.GetString("numero_adherent"),
                        Nom = r.GetString("nom"),
                        Prenom = r.GetString("prenom"),
                        NombreSeances = r.GetInt32("nombre_seances")
                    };

                    statistiques.ParticipantsPlusActifs.Add(participant);
                }
            }


            // PRIX MOYEN DES ACTIVITES PAR PARTICIPANT

            commande.CommandText = @"SELECT *
                             FROM prix_moyen_activite_participant
                             ORDER BY nom, prenom";

            using (var r = await commande.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    StatistiqueParticipant participant = new StatistiqueParticipant
                    {
                        NumeroAdherent = r.GetString("numero_adherent"),
                        Nom = r.GetString("nom"),
                        Prenom = r.GetString("prenom"),
                        PrixMoyen = r.GetDouble("prix_moyen")
                    };

                    statistiques.PrixMoyensParticipants.Add(participant);
                }
            }


            // NOTES MOYENNES PAR ACTIVITE

            commande.CommandText = @"SELECT *
                             FROM note_activite
                             ORDER BY nom_activite";

            using (var r = await commande.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    double? noteMoyenne = null;

                    if (!r.IsDBNull(r.GetOrdinal("note_moyenne")))
                    {
                        noteMoyenne = r.GetDouble("note_moyenne");
                    }

                    StatistiqueActivite activite = new StatistiqueActivite
                    {
                        NomActivite = r.GetString("nom_activite"),
                        NoteMoyenne = noteMoyenne
                    };

                    statistiques.NotesActivites.Add(activite);
                }
            }


            // MOYENNE GENERALE DES NOTES

            commande.CommandText = @"SELECT *
                             FROM note_toutes_activites_moyenne";

            using (var r = await commande.ExecuteReaderAsync())
            {
                if (await r.ReadAsync())
                {
                    if (!r.IsDBNull(r.GetOrdinal("note_moyenne")))
                    {
                        statistiques.NoteMoyenneGenerale =
                            r.GetDouble("note_moyenne");
                    }
                }
            }


            // NOMBRE TOTAL DE PARTICIPANTS PAR ACTIVITE

            commande.CommandText = @"SELECT *
                             FROM nombre_participant_total_activite
                             ORDER BY nombre_participants DESC";

            using (var r = await commande.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    StatistiqueActivite activite = new StatistiqueActivite
                    {
                        NomActivite = r.GetString("nom_activite"),
                        NombreParticipants = r.GetInt32("nombre_participants")
                    };

                    statistiques.ParticipantsActivites.Add(activite);
                }
            }


            // NOMBRE MOYEN DE PARTICIPANTS PAR MOIS

            commande.CommandText = @"SELECT *
                             FROM nombre_participant_moyen_activite_mois
                             ORDER BY mois";

            using (var r = await commande.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    StatistiqueMois mois = new StatistiqueMois
                    {
                        Mois = r.GetInt32("mois"),
                        MoyenneParticipants = r.GetDouble("moyenne_participants")
                    };

                    statistiques.ParticipantsMois.Add(mois);
                }
            }

            return statistiques;
        }
    }
}
