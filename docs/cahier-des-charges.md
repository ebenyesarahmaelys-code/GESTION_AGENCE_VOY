| Élément | Choix |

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

