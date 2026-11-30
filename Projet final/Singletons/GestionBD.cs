using Microsoft.WindowsAppSDK.Runtime.Packages;
using Projet_final.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using MySql.Data.MySqlClient;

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


        public event PropertyChangedEventHandler PropertyChanged;

        private GestionBD()
        {
            listeSeances = new ObservableCollection<Seance>();
            listeInscriptions = new ObservableCollection<Inscription>();
            listeCategories = new ObservableCollection<Categorie>();
            listeAdministrateurs = new ObservableCollection<Administrateur>();
            listeAdherents = new ObservableCollection<Adherent>();
            listeActivites = new ObservableCollection<Activite>();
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

        public void chargerListeActivites()
        {

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from activite INNER JOIN categorie c ON activite.id_categorie = c.id_categorie";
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

                Activite a = new Activite
                {
                    IdActivite = idActivite,
                    NomActivite = nomActivite,
                    CoutOrganisation = coutOrganisation,
                    PrixVente = prixVente,
                    IdCategorie = idCategorie,
                    UrlImgActivite = urlImg,
                    NomCategorie = nomCategorie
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


    }
}
