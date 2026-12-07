\# Cahier des charges : TransGest



\## 1. Introduction et contexte



Le transport interurbain par car occupe une place importante dans les

déplacements entre les grandes villes du Cameroun, notamment Yaoundé,

Douala et Bafoussam. Dans de nombreuses agences, la vente des billets, la

gestion des départs et le suivi de la caisse se font encore de manière

manuelle, ce qui provoque des erreurs : un même siège vendu deux fois,

des paiements mal suivis, des départs difficiles à organiser.



Le projet TransGest est une application de bureau destinée à une agence de

voyage interurbain. Elle permet de gérer les lignes, les véhicules, les

chauffeurs, les départs, les clients, les réservations de sièges, les

paiements (espèces, Orange Money, MTN MoMo) et l'émission de billets.



Ce cahier des charges décrit les objectifs, les acteurs, les besoins et

les contraintes du projet. Il a été rédigé dans le cadre d'un travail de

groupe de quatre membres, avec une répartition claire des tâches et un

suivi du code sur Git.



\## 2. Objectifs du projet



\### Objectif général

Concevoir et réaliser une application de bureau permettant à une agence

de voyage interurbain de gérer l'ensemble de son activité : lignes,

véhicules, personnel, départs, réservations, paiements et billets.



\### Objectifs spécifiques

\- Gérer les lignes, les cars (standard et VIP), les chauffeurs et les

&#x20; employés de l'agence.

\- Planifier les départs en évitant qu'un car ou un chauffeur soit

&#x20; affecté à deux départs à la même heure.

\- Réserver un siège sur un plan du car et empêcher la vente du même

&#x20; siège à deux clients.

\- Enregistrer les paiements par Orange Money, MTN MoMo ou espèces.

\- Émettre des billets portant un numéro unique, et conserver

&#x20; l'historique des ventes.

\- Permettre à l'administrateur de suivre l'activité de la caisse en

&#x20; direct, depuis un autre poste du réseau.

\- Offrir une interface claire, adaptée à chaque rôle (caissier, chef

&#x20; d'agence, contrôleur, administrateur).



\## 3. Acteurs et rôles



Le système distingue cinq acteurs. Chacun accède à des écrans propres

à son rôle après la connexion.



| Acteur | Rôle dans le système |

|---|---|

| Caissier | Travaille au guichet : enregistre les clients, réserve les sièges, encaisse les paiements et remet les billets. |

| Chef d'agence | Pilote l'activité : planifie les départs, suit les ventes et l'occupation des cars. |

| Contrôleur | Gère l'embarquement : vérifie les billets des passagers avant le départ. |

| Administrateur | Gère les données de base (lignes, cars, chauffeurs, employés) et suit l'activité de la caisse en direct. |

| Client | Consulte les départs et gère ses réservations (espace en ligne, à venir). |



Chaque employé dispose d'un identifiant et d'un mot de passe protégé

(haché) ; l'accès aux fonctions dépend de son rôle.



\## 4. Besoins fonctionnels



\### BF1. Authentification et rôles

\- Connexion par identifiant et mot de passe.

\- Affichage de l'écran d'accueil selon le rôle de l'utilisateur.



\### BF2. Gestion des données de base

\- CRUD des lignes (ville de départ, ville d'arrivée, prix).

\- CRUD des employés (nom, rôle, identifiants).

\- CRUD des cars (Standard et VIP) et des chauffeurs.

\- CRUD des clients (nom, téléphone, CNI saisie manuellement).



\### BF3. Gestion des départs

\- Création d'un départ (ligne, car, chauffeur, date et heure).

\- Affichage des départs du jour et clôture d'un départ.

\- Interdiction d'affecter un car ou un chauffeur à deux départs à

&#x20; la même heure.



\### BF4. Réservation

\- Affichage du plan des sièges du car.

\- Choix d'un siège et interdiction de vendre deux fois le même siège.

\- Annulation et report d'une réservation.



\### BF5. Paiement et billets

\- Paiement par Orange Money, MTN MoMo ou espèces.

\- Émission d'un billet avec un numéro unique après paiement.

\- Consultation de l'historique des ventes.



\### BF6. Suivi de l'activité

\- Journal des opérations (ajout, modification, suppression)

&#x20; consultable en direct par l'administrateur depuis un autre poste.



\## 5. Besoins non fonctionnels



\- \*\*Sécurité\*\* : les mots de passe sont stockés sous forme hachée

&#x20; (PBKDF2) et jamais en clair. L'accès aux écrans dépend du rôle.

\- \*\*Fiabilité des données\*\* : un siège ne peut pas être vendu deux

&#x20; fois, et un car ou un chauffeur ne peut pas être sur deux départs

&#x20; à la même heure. Les requêtes SQL sont paramétrées.

\- \*\*Disponibilité en réseau\*\* : plusieurs postes se connectent à la

&#x20; même base MySQL ; l'administrateur voit l'activité de la caisse

&#x20; en direct depuis un autre poste.

\- \*\*Ergonomie\*\* : interface claire et sobre, adaptée à chaque rôle,

&#x20; utilisable par un caissier sans formation longue.

\- \*\*Performance\*\* : les opérations courantes (recherche d'un départ,

&#x20; réservation, paiement) répondent en moins de quelques secondes.

\- \*\*Maintenabilité\*\* : code organisé en couches (Core, Data, App),

&#x20; classes abstraites et interface IRepository, un dépôt par entité,

&#x20; travail suivi sur Git avec une branche par fonctionnalité.



\## 6. Contraintes techniques

&#x20;  | Élément | Choix |

|---|---|

| Langage et plateforme | C# sur .NET 10 |

| Interface | WPF, architecture MVVM |

| Base de données | MySQL, hébergée avec WampServer (SQLite refusé par l'enseignant) |

| Génération des billets | QuestPDF (PDF) et QRCoder (QR code) |

| Sécurité des mots de passe | Hachage PBKDF2 |

| Modélisation | PowerAMC (diagrammes UML) |

| Gestion de versions | Git et GitHub, une branche par fonctionnalité, fusion par Pull Request |

| Environnement | Windows, postes reliés au même réseau local |



Le projet est organisé en trois parties : TransGest.Core (logique

métier), TransGest.Data (accès à la base MySQL) et TransGest.App

(écrans WPF et billets PDF).





\## 7. Planning et répartition des tâches

| Membre | Responsabilités |

|---|---|

| EBENYE Sarah | Base du projet, interface graphique, connexion et rôles, réservation des sièges, annulation et report, scan de la CNI, fusion des Pull Requests et tests finaux |

| FODOUOP Tracy (cheffe de groupe) | Modélisation UML, cahier des charges, CRUD des lignes, CRUD des employés |

| KACKTOM Louis | CRUD des cars et des chauffeurs, gestion des départs |

| OMPIBA | CRUD des clients, paiements Orange Money et MTN MoMo, billets, historique des ventes |



Le travail est organisé par fonctionnalité : chaque membre crée une

branche par tâche, la termine, ouvre une Pull Request puis passe à la

suivante. La date de rendu est fixée au jeudi.



\## 8. Conclusion

&#x20;Ce cahier des charges définit le cadre du projet TransGest : son

contexte, ses objectifs, ses acteurs, ses besoins fonctionnels et non

fonctionnels, ses contraintes techniques et la répartition du travail

au sein de l'équipe.



Il servira de référence tout au long du développement et de la

modélisation UML (cas d'utilisation, classes, séquence). La solution

retenue, une application WPF reliée à une base MySQL partagée, répond

aux besoins d'une agence de voyage interurbain : fiabiliser la vente

des billets, organiser les départs et suivre la caisse en temps réel.





