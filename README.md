# ARK Server Manager – version communautaire

Cette publication est une version communautaire non officielle d’ARK Server Manager (ASM).

Le dépôt historique de l’outil semble ne plus être maintenu par son développeur. Cette version est publiée afin de permettre l’étude, la vérification et la maintenance indépendante du code.

## Modification apportée

Une seule modification fonctionnelle a été réalisée par rapport à la version d’origine `1.1.447.1` : l’accélération de l’affichage de la liste des mods Workshop.

Le catalogue Workshop est chargé en mémoire puis indexé par identifiant de mod. Les recherches répétées dans le catalogue et dans la liste des mods installés utilisent désormais des index rapides au lieu de recherches linéaires répétées.

La logique de détection des mods obsolètes, la comparaison avec Steam, la gestion des serveurs, les profils et les autres fonctions n’ont pas été volontairement modifiés.

Le résultat observé sur le serveur de test est un affichage de la liste des mods en environ cinq secondes, contre un chargement beaucoup plus long dans la version d’origine.

## Version publiée

`1.1.449.1`

Cette version est supérieure à la dernière version historique `1.1.447.1`. Elle ne constitue pas une version officielle du développeur original et ne doit pas être présentée comme telle.

## Contenu

- `source/` : projet source reconstruit et modifié ;
- `decompiled/` : code décompilé issu des binaires historiques ;
- `release/` : package complet compilé, sans configuration personnelle ;
- `LICENSE` : licence MIT conservée ;
- `versions.json` : suivi local de la livraison.

Les configurations personnelles, clés API, mots de passe, profils de serveurs, journaux et données propres à une installation ne sont pas publiés.

## Installation

Télécharger l’archive ZIP de la release, l’extraire dans un répertoire indépendant, puis lancer `ARK Server Manager.exe`.

Avant toute utilisation sur un serveur, effectuer une sauvegarde de l’installation existante et vérifier les chemins de données et les paramètres propres à l’environnement.

## Licence

Le code est publié sous licence MIT, conformément à la licence présente dans le dépôt historique. Les composants tiers restent soumis à leurs propres licences.

Cette publication communautaire n’est ni affiliée au développeur original ni une version officielle d’ARK Server Manager.
