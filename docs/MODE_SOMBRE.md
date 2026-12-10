# Mode sombre / mode clair

TransGest propose deux apparences : le mode clair (par défaut) et le mode sombre.

## Principe

- `Styles/Theme.xaml` définit les couleurs du mode clair sous forme de pinceaux nommés
  (`Fond`, `Panneau`, `Texte`, `Bordure`, `Ambre`, etc.).
- `Styles/ThemeSombre.xaml` redéfinit **les mêmes noms** avec des couleurs sombres.
- Quand le mode sombre est activé, ce dictionnaire est ajouté après le premier :
  ses pinceaux remplacent ceux du mode clair, sans toucher au code des écrans.
- Les écrans utilisent `{DynamicResource ...}` : WPF relit alors la couleur quand le thème change.

## Fichiers

| Fichier | Rôle |
|---|---|
| `Styles/ThemeSombre.xaml` | palette sombre (18 pinceaux) |
| `GestionTheme.cs` | bascule entre les deux thèmes et mémorisation du choix |
| `Views/BoutonTheme.xaml` | bouton « Mode sombre / Mode clair » |

## Mémorisation du choix

Le dernier mode choisi est enregistré dans `%AppData%\TransGest\theme.txt`
et relu au démarrage. Si le fichier est illisible, l'application reste en mode clair.