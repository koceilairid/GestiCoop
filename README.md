\# GestiCoop



Gestionnaire de stages coopératifs — projet fil rouge du cours IFM30739 Développement d'application de bureau (Collège La Cité, Automne 2026).



\## TP2 — Squelette du projet



\- Solution .NET 8 créée avec le CLI (`dotnet new sln`, `dotnet new wpf`)

\- Fenêtre d'accueil WPF avec un Grid de 4 rangées : en-tête, navigation, contenu, barre d'état



\## Capture d'écran



!\[Fenêtre d'accueil GestiCoop](capture.png)


## Application complète

- Connexion avec trois rôles : étudiant, entreprise et coordonnateur
- Tableau de bord avec les vrais totaux
- Offres, étudiants, entreprises et candidatures : ajouter, modifier, supprimer
- Recherche et filtre pour les étudiants et les entreprises
- Rapports et export en fichier CSV (Excel)
- Sauvegarde automatique dans `%AppData%\GestiCoop\donnees.json`

### Comptes de démonstration

| Rôle | Matricule | Mot de passe | Droits |
|---|---|---|---|
| Étudiant | 2024001 | etudiant123 | Consulter, ajouter une candidature |
| Entreprise | ENT001 | entreprise123 | Consulter, gérer les offres |
| Coordonnateur | COORD01 | coord123 | Tout gérer |

Pour repartir des données de départ, fermer l'application et supprimer le fichier `donnees.json`.
