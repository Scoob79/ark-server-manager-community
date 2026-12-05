# ARK Server Manager 1.1.449.1 — version communautaire

Cette version est une publication communautaire non officielle d’ARK Server Manager. Le dépôt historique contient déjà une branche `source` avec le code original, les projets Visual Studio et la solution : [source originale](https://github.com/Bletch1971/ServerManagers/tree/source/src). Le développement du logiciel original n’étant plus maintenu par son développeur, cette version propose une compilation communautaire avec une modification ciblée, sous la licence MIT conservée dans le dépôt historique.

## Modification unique

La seule modification fonctionnelle apportée concerne l’affichage de la liste des mods Steam Workshop : le catalogue est chargé en mémoire puis indexé afin d’éviter les recherches répétées. Sur notre serveur de test, la liste s’affiche désormais en environ cinq secondes au lieu d’un chargement particulièrement long.

La détection des mises à jour, la comparaison avec Steam, la gestion des profils et des serveurs ainsi que les autres fonctions n’ont pas été volontairement modifiées.

## Transparence

Le dépôt contient la copie de travail du code source public, les éléments décompilés utilisés pour vérification et les fichiers de publication afin que chacun puisse contrôler le périmètre de la modification. Les configurations personnelles, secrets, journaux et profils de serveurs ne sont pas publiés.

## Téléchargement direct

[Télécharger le programme complet au format ZIP](https://github.com/Scoob79/ark-server-manager-community/releases/download/v1.1.449.1/ARK-Server-Manager-1.1.449.1-public.zip)

Cette version n’est pas une version officielle d’ARK Server Manager. Elle est fournie sous licence MIT, sans garantie, et doit être testée sur une copie de l’installation avant tout usage en production.
