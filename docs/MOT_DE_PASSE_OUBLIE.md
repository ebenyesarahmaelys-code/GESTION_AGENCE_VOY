# Mot de passe oublié (espace voyageur)

## Pour le voyageur

1. Écran de connexion de l'espace voyageur : **Mot de passe oublié ?**
2. Il tape son téléphone. Un code à 6 chiffres part à l'adresse e-mail de son compte.
3. Il tape le code (valable 15 minutes, 5 essais) et son nouveau mot de passe.

Le code n'est jamais enregistré en clair dans la base, seulement son empreinte (table `CodesClients`), comme les mots de passe.

## Solution de secours au guichet

Pas d'e-mail dans le compte, ou pas d'internet : le voyageur vient au guichet avec sa CNI.
L'agent ouvre **Clients**, choisit le client, tape un nouveau mot de passe dans le dernier champ et enregistre.

## Régler l'envoi des e-mails (une fois, sur le PC qui sert de serveur)

Il faut un compte Gmail pour l'agence, avec la validation en deux étapes activée.

1. Sur https://myaccount.google.com : **Sécurité** > **Validation en deux étapes** > l'activer.
2. Puis **Mots de passe des applications** (ou https://myaccount.google.com/apppasswords) : nom « TransGest » > **Créer**. Google affiche 16 lettres.
3. Créer le fichier `%AppData%\TransGest\gmail.txt` avec deux lignes :

```
transgest.agence@gmail.com
abcd efgh ijkl mnop
```

Ce fichier reste sur le PC. Il ne doit jamais être ajouté à Git.

Plus simple : l'administrateur peut faire ce réglage dans l'onglet **Règles de vente** (partie « Envoi des e-mails »).
Le bouton **Enregistrer et envoyer un e-mail de test** écrit le fichier et dit tout de suite si Gmail accepte le compte.
Une troisième adresse, facultative, reçoit les rapports du chef d'agence (PDF en pièce jointe).

Si un e-mail ne part pas (colis, liste d'attente, rapport), une notification « E-mail non envoyé » donne la raison dans la cloche.
