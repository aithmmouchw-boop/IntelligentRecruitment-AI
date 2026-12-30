-- Vérifier les tables, moteurs, migrations, rôles et relations de recrutement_db.
USE recrutement_db;

SELECT TABLE_NAME, ENGINE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = DATABASE()
ORDER BY TABLE_NAME;

SELECT CONSTRAINT_NAME, TABLE_NAME, COLUMN_NAME,
       REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME, DELETE_RULE
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE k
JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS r
  USING (CONSTRAINT_SCHEMA, CONSTRAINT_NAME, TABLE_NAME)
WHERE k.TABLE_SCHEMA = DATABASE()
  AND k.REFERENCED_TABLE_NAME IS NOT NULL
ORDER BY k.TABLE_NAME, k.CONSTRAINT_NAME;

SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory ORDER BY MigrationId;
SELECT Id, Name FROM AspNetRoles ORDER BY Name;
SELECT Email, Prenom, Nom, ConsentementRgpd FROM AspNetUsers;
SELECT Id, Titre, Lieu, LieuReferenceId, RecruteurId, TypeContrat, EstOuverte FROM OffresEmploi;
SELECT oc.OffreEmploiId, o.Titre, c.Nom AS Competence
FROM OffresEmploiCompetences oc
JOIN OffresEmploi o ON o.Id = oc.OffreEmploiId
JOIN Competences c ON c.Id = oc.CompetenceId
ORDER BY o.Titre, c.Nom;
SELECT Id, OffreEmploiId, CandidatId, Statut, DateDepot FROM Candidatures;
SELECT Id, CandidatureId, DateHeure, Mode, Statut FROM Entretiens;
SELECT Id, Nom FROM Competences ORDER BY Nom;
SELECT Id, Ville FROM LieuxReference ORDER BY Ville;
SELECT Id, Niveau, Source, Horodatage FROM JournauxSysteme ORDER BY Horodatage DESC;
