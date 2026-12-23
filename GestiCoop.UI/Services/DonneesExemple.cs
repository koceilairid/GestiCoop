namespace GestiCoop.UI;

// Les données de départ, utilisées seulement au premier lancement
public static class DonneesExemple
{
    public static ContenuFichier Creer()
    {
        var c = new ContenuFichier();

        // Comptes de démonstration (voir le README)
        c.Comptes.Add(Session.CreerCompte("2024001", "Koceila Irid", "Étudiant", "etudiant123"));
        c.Comptes.Add(Session.CreerCompte("ENT001", "Isabelle Roy", "Entreprise", "entreprise123"));
        c.Comptes.Add(Session.CreerCompte("COORD01", "Coordonnateur des stages", "Coordonnateur", "coord123"));

        c.Etudiants.Add(new Etudiant { Nom = "Tremblay", Prenom = "Sophie", Programme = "Informatique", Courriel = "s.tremblay@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Nguyen", Prenom = "Minh", Programme = "Informatique", Courriel = "m.nguyen@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Dubois", Prenom = "Élodie", Programme = "Génie logiciel", Courriel = "e.dubois@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Okonkwo", Prenom = "Chidi", Programme = "Cybersécurité", Courriel = "c.okonkwo@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Lavoie", Prenom = "Xavier", Programme = "Informatique", Courriel = "x.lavoie@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Gagnon", Prenom = "Julie", Programme = "Génie logiciel", Courriel = "j.gagnon@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Roy", Prenom = "Marc", Programme = "Cybersécurité", Courriel = "m.roy@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Côté", Prenom = "Amélie", Programme = "Informatique", Courriel = "a.cote@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Diallo", Prenom = "Aminata", Programme = "Génie logiciel", Courriel = "a.diallo@etud.lacite.ca" });
        c.Etudiants.Add(new Etudiant { Nom = "Bouchard", Prenom = "Louis", Programme = "Cybersécurité", Courriel = "l.bouchard@etud.lacite.ca" });

        c.Entreprises.Add(new Entreprise { Nom = "Tech Solutions Inc.", SiteWeb = "techsolutions.ca", Secteur = "Développement logiciel", ContactNom = "Isabelle Roy", PostesOfferts = 3, DateLimite = new DateTime(2025, 11, 30), Statut = "Active" });
        c.Entreprises.Add(new Entreprise { Nom = "Nexus Corp", SiteWeb = "nexuscorp.com", Secteur = "Infrastructure Cloud", ContactNom = "Marc-André Lepage", PostesOfferts = 2, DateLimite = new DateTime(2025, 12, 15), Statut = "Active" });
        c.Entreprises.Add(new Entreprise { Nom = "DataViz Labs", SiteWeb = "dataviz.io", Secteur = "Data & Intelligence artificielle", ContactNom = "Sophie Chen", PostesOfferts = 4, DateLimite = new DateTime(2025, 11, 1), Statut = "Active" });
        c.Entreprises.Add(new Entreprise { Nom = "Innolab", SiteWeb = "innolab.ca", Secteur = "Innovation & R&D", ContactNom = "Julien Lavoie", PostesOfferts = 1, DateLimite = new DateTime(2025, 10, 20), Statut = "Archivée" });
        c.Entreprises.Add(new Entreprise { Nom = "PixelForge Studio", SiteWeb = "pixelforge.ca", Secteur = "Développement jeux vidéo", ContactNom = "Nathalie Morin", PostesOfferts = 2, DateLimite = new DateTime(2025, 12, 1), Statut = "Active" });
        c.Entreprises.Add(new Entreprise { Nom = "CloudSync", SiteWeb = "cloudsync.io", Secteur = "SaaS / DevOps", ContactNom = "Alain Bergeron", PostesOfferts = 3, DateLimite = new DateTime(2025, 12, 31), Statut = "Active" });

        var limite = DateTime.Today.AddMonths(1);
        c.Offres.Add(new OffreStage { Titre = "Développeur WPF", Secteur = "Informatique", Statut = "Ouvert", DureeSemaines = 12, DateLimite = limite, Entreprise = c.Entreprises[0] });
        c.Offres.Add(new OffreStage { Titre = "Analyste données", Secteur = "Finance", Statut = "Fermé", DureeSemaines = 16, DateLimite = limite, Entreprise = c.Entreprises[2] });
        c.Offres.Add(new OffreStage { Titre = "Designer UX", Secteur = "Design", Statut = "Ouvert", DureeSemaines = 12, DateLimite = limite, Entreprise = c.Entreprises[4] });
        c.Offres.Add(new OffreStage { Titre = "Technicien réseau", Secteur = "TI", Statut = "En cours", DureeSemaines = 14, DateLimite = limite, Entreprise = c.Entreprises[1] });

        c.Candidatures.Add(new Candidature { Etudiant = c.Etudiants[0], Offre = c.Offres[0], Statut = "En attente" });
        c.Candidatures.Add(new Candidature { Etudiant = c.Etudiants[1], Offre = c.Offres[2], Statut = "Acceptée" });

        return c;
    }
}
