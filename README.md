# Portail de recrutement — ASP.NET Core 8 MVC + MySQL/WampServer

## Prérequis
- WampServer et MySQL démarrés sur `127.0.0.1:3306`.
- .NET 8 SDK.

## Base de données
La connexion locale par défaut (`appsettings.json`) utilise `recrutement_db`, `root`, sans mot de passe et SSL désactivé pour la connexion locale. Si nécessaire, définis `ConnectionStrings__DefaultConnection` dans PowerShell avant `dotnet run`.

Les migrations s'appliquent au démarrage. Le moteur InnoDB est imposé aux connexions EF afin que les clés étrangères soient appliquées même si WampServer est configuré par défaut en MyISAM.

Le schéma comprend 14 tables applicatives et `__EFMigrationsHistory` :
- Identity : `AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserRoles`, `AspNetUserTokens`, `AspNetRoleClaims`.
- Recrutement : `OffresEmploi`, `Candidatures`, `Entretiens`.
- Référentiels/journaux : `Competences`, `LieuxReference`, `JournauxSysteme`.
- Association offre-compétences : `OffresEmploiCompetences`.

Relations métier : un recruteur possède plusieurs offres ; une offre référence une ville et plusieurs compétences ; une offre peut recevoir plusieurs candidatures ; chaque candidature référence un candidat et une offre ; elle peut avoir plusieurs entretiens. Un candidat ne peut postuler qu'une fois à la même offre. Les suppressions d'offre suppriment ses candidatures, entretiens et associations de compétences. Les offres et candidatures empêchent la suppression en cascade des comptes qu'elles référencent.

Les formulaires de création/modification d'offre sélectionnent les villes et compétences des référentiels. Le technicien peut gérer ces listes ; une ville déjà utilisée par une offre ne peut pas être supprimée.

Le script SQL vérifiable est `Data/Migrations/InitialMySql.sql`. Les requêtes de contrôle sont dans `Database/RecrutementDB_Check.sql`.

## Comptes internes
Dans le dossier `Recrutement.Web`, définis les mots de passe avec User Secrets avant de lancer l'application :

```powershell
dotnet user-secrets set "SeedUsers:AdminPassword" "VotreMotDePasseAdmin123!"
dotnet user-secrets set "SeedUsers:TechnicienPassword" "VotreMotDePasseTech123!"
```

Les mots de passe doivent comporter au moins 8 caractères, une majuscule, une minuscule et un chiffre. L’e-mail administrateur est lu dans `SeedUsers:AdminEmail` (`appsettings.json` ou User Secrets). E-mail technicien par défaut : `support.tech@entreprise.fr`.

## E-mails (mot de passe oublié et notifications)
```powershell
dotnet user-secrets set "Email:SmtpUsername" "votre.adresse@gmail.com"
dotnet user-secrets set "Email:SmtpPassword" "mot-de-passe-d-application"
```
Sans ces réglages, les notifications sont simulées et la réinitialisation du mot de passe est indisponible.

## Lancer
```powershell
cd Recrutement.Web
dotnet run
```

Ouvre l'adresse affichée par le terminal. Les formulaires POST utilisent des jetons anti-CSRF ; les actions de gestion sont protégées par rôles et vérifications de propriété.

## Migrations suivantes
```powershell
dotnet ef migrations add NomDeLaMigration
dotnet ef database update
```
