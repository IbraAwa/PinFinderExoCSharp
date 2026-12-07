# OPÉRATION EL JEFE — Mission 1 : le coffre (variante C#)

*Confidentiel. Destruction après lecture.*

Agent,

Votre cellule vous a contacté personnellement. Vous êtes les meilleurs, et c'est pour ça qu'on fait appel à vous.

La mission El Jefe vise le cartel de Sinaloa et son chef. Dans cette mission, une sous-mission concerne un coffre numérique, `coffre.zip`, saisi lors d'une perquisition. Il est verrouillé par un code PIN à 4 chiffres, et personne n'a réussi à l'ouvrir. Le coffre est impossible à ouvrir à la main : c'est pour ça qu'on compte sur vous.

**Votre mission**

1. Écrivez l'algorithme qui teste tous les codes possibles, de `0000` à `9999`.
2. Pour chaque code, essayez d'ouvrir le coffre. Une mauvaise combinaison ne doit pas faire planter le programme.
3. Dès que le bon code est trouvé, arrêtez la recherche et récupérez le contenu du coffre.

## Ce repo, c'est quoi ?

La version C# de la mission. Le `coffre.zip` est le même que celui de la mission officielle : si vous le craquez ici, vous obtenez le vrai flag et la vraie adresse de l'intranet, directement soumissibles sur la plateforme.

Comme en Java, .NET ne sait pas ouvrir nativement un zip protégé par mot de passe. Toute cette partie est **déjà écrite pour vous** dans `TesterPin`, grâce à la librairie [SharpZipLib](https://github.com/icsharpcode/SharpZipLib) (ajoutée automatiquement par le `.csproj`).

**Vous n'avez vraiment qu'une seule chose à écrire : la boucle, dans `TrouverPin`.** Tout le reste (ouvrir le coffre, lire le fichier) est fourni. Ne touchez pas à `TesterPin`.

## Lancer

Il vous faut le [SDK .NET](https://dotnet.microsoft.com/download) (8.0 ou plus). Depuis ce dossier :

```bash
dotnet run
```

> Au tout premier lancement, .NET télécharge la librairie SharpZipLib (connexion internet nécessaire une seule fois, ensuite c'est en cache).

Avec `TrouverPin` vide (TODO non rempli), le programme affiche `Aucun PIN trouve.` — c'est normal, c'est à vous de jouer.

## Et après ?

Le flag et l'adresse affichés par le programme sont les vrais : vous pouvez les soumettre directement sur la plateforme, rien d'autre à faire.

*Fin du message.*
