USE BulletinDB;
GO

-- LE CODE CONCERNANT LES PERSONNES A ÉTÉ FAIT PAR LA IA. JE LUI AI DONNÉ MA BD, DES VALEURS PAR DÉFAUT
--	AVEC DES NOMS ET JE LUI AI DEMANDÉ DE CREER BEAUCOUP DE DONNÉES POUR LA BD.
INSERT INTO Etudiants (Matricule, Nom, Prenom, Groupe) VALUES
 (N'E101', N'Brandon', N'Daddy', N'104'),
 (N'E102', N'Mama', N'Joe', N'104'),
 (N'E103', N'leGrand', N'Mamadou', N'104'),
 (N'E104', N'LePilote', N'Durel', N'104'),
 (N'E105', N'LeMedcin', N'Durel', N'104'),
 (N'E106', N'CafeMcDo', N'Kedi', N'104'),
 (N'E107', N'LeBogue', N'Maxime', N'104'),
 (N'E108', N'LaCompile', N'Karine', N'104'),
 (N'E109', N'NullPointer', N'Felix', N'104'),
 (N'E201', N'LeGeni', N'Eloi', N'206'),
 (N'E202', N'KnowsPhp', N'Namawry', N'206'),
 (N'E203', N'Lhumoriste', N'Emmanuel', N'206'),
 (N'E204', N'LeStudieu', N'Habib', N'206'),
 (N'E205', N'LeChinois', N'Halston', N'206'),
 (N'E206', N'LaPatiente', N'Jade', N'206'),
 (N'E207', N'PointVirgule', N'Tommy', N'206'),
 (N'E208', N'StackOverflow', N'Chloe', N'206'),
 (N'E501', N'Cpremium', N'Daniel', N'506'),
 (N'E502', N'Enretard', N'Ramiro', N'506'),
 (N'E503', N'Yamal', N'Lamine', N'506'),
 (N'E504', N'Bigback', N'Brandon', N'506'),
 (N'E505', N'LeGamer', N'Alexis', N'506'),
 (N'E506', N'LundiMatin', N'Nadia', N'506'),
 (N'E507', N'DormEncore', N'Olivier', N'506'),
 (N'E508', N'TropDeCafe', N'Sandra', N'506');

INSERT INTO Matieres (CodeMatiere, NomMatiere, Coefficient) VALUES
 (N'PRO', N'Programmation', 3), (N'MAT', N'Mathématiques', 2), (N'BD', N'Bases de données', 3);

INSERT INTO Notes (IdEtudiant, IdMatiere, Valeur, Session) VALUES
 (1,1,85,N'Normale'), (1,2,70,N'Normale'), (1,3,78,N'Normale'),
 (2,1,62,N'Normale'), (2,2,55,N'Normale'), (2,3,68,N'Normale'),
 (3,1,91,N'Normale'), (3,2,88,N'Normale'), (3,3,84,N'Normale'),
 (4,1,79,N'Normale'), (4,2,79,N'Normale'), (4,3,79,N'Normale'),
 (5,1,85,N'Normale'), (5,2,70,N'Normale'), (5,3,79,N'Normale'),
 (6,1,72,N'Normale'), (6,2,65,N'Normale'), (6,3,70,N'Normale'),
 (7,1,50,N'Normale'), (7,2,60,N'Normale'), (7,3,55,N'Normale'),
 (8,1,88,N'Normale'), (8,2,92,N'Normale'), (8,3,90,N'Normale'),
 (9,1,58,N'Normale'), (9,2,58,N'Normale'), (9,3,60,N'Normale'),
 (10,1,98,N'Normale'), (10,2,97,N'Normale'), (10,3,99,N'Normale'),
 (11,1,90,N'Normale'), (11,2,72,N'Normale'), (11,3,94,N'Normale'),
 (12,1,74,N'Normale'), (12,2,68,N'Normale'), (12,3,71,N'Normale'),
 (13,1,95,N'Normale'), (13,2,93,N'Normale'), (13,3,96,N'Normale'),
 (14,1,84,N'Normale'), (14,2,88,N'Normale'), (14,3,81,N'Normale'),
 (15,1,77,N'Normale'), (15,2,80,N'Normale'), (15,3,75,N'Normale'),
 (16,1,52,N'Normale'), (16,2,61,N'Normale'), (16,3,57,N'Normale'),
 (17,1,83,N'Normale'), (17,2,76,N'Normale'), (17,3,85,N'Normale'),
 (18,1,92,N'Normale'), (18,2,86,N'Normale'), (18,3,95,N'Normale'),
 (19,1,70,N'Normale'), (19,2,64,N'Normale'), (19,3,73,N'Normale'),
 (20,1,80,N'Normale'), (20,2,75,N'Normale'), (20,3,78,N'Normale'),
 (21,1,71,N'Normale'), (21,2,69,N'Normale'), (21,3,74,N'Normale'),
 (22,1,81,N'Normale'), (22,2,58,N'Normale'), (22,3,77,N'Normale'),
 (23,1,60,N'Normale'), (23,2,63,N'Normale'), (23,3,59,N'Normale'),
 (25,1,89,N'Normale'), (25,2,84,N'Normale'), (25,3,87,N'Normale');

INSERT INTO Notes (IdEtudiant, IdMatiere, Valeur, Session) VALUES
 (7,1,75,N'Rattrapage'), (9,2,40,N'Rattrapage'), (16,3,70,N'Rattrapage'), (22,2,66,N'Rattrapage');
GO
