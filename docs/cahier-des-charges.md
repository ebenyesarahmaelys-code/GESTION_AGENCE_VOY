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

