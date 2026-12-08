using System.Collections.ObjectModel;

namespace Projet_final.Models
{
    public class Statistiques
    {
        public ObservableCollection<StatistiqueParticipant> ParticipantsPlusActifs;
        public ObservableCollection<StatistiqueParticipant> PrixMoyensParticipants;
        public ObservableCollection<StatistiqueActivite> NotesActivites;
        public ObservableCollection<StatistiqueActivite> ParticipantsActivites;
        public ObservableCollection<StatistiqueMois> ParticipantsMois;

        public double? NoteMoyenneGenerale { get; set; }

        public Statistiques()
        {
            ParticipantsPlusActifs = new ObservableCollection<StatistiqueParticipant>();
            PrixMoyensParticipants = new ObservableCollection<StatistiqueParticipant>();
            NotesActivites = new ObservableCollection<StatistiqueActivite>();
            ParticipantsActivites = new ObservableCollection<StatistiqueActivite>();
            ParticipantsMois = new ObservableCollection<StatistiqueMois>();
        }
    }
}