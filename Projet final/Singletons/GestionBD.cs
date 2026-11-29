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
            commande.CommandText = "Select * from activite";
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

                Activite a = new Activite
                {
                    IdActivite = idActivite,
                    NomActivite = nomActivite,
                    CoutOrganisation = coutOrganisation,
                    PrixVente = prixVente,
                    IdCategorie = idCategorie,
                    UrlImgActivite = urlImg
                };
                listeActivites.Add(a);
            }
        }



    }
}
