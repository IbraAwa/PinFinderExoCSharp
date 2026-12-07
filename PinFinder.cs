// ============================================================
// MISSION 1 : le coffre (version C# - tu n'as QUE l'algo a ecrire)
//
// Fichier a ouvrir : coffre.zip (il est deja dans ce dossier).
//
// .NET ne sait pas ouvrir nativement un zip protege par mot de passe
// (comme Java). Tout ce cote-la est deja fait pour toi dans TesterPin,
// grace a la librairie SharpZipLib (ajoutee dans le .csproj).
//
// >>> Tu n'ecris QUE la boucle, dans TrouverPin. Rien d'autre. <<<
// Ne touche pas a TesterPin : elle ne teste qu'UN seul PIN a la fois.
//
// Pour lancer (depuis ce dossier) :
//     dotnet run
// ============================================================
using ICSharpCode.SharpZipLib.Zip;

class PinFinder
{
    const string CheminZip = "coffre.zip";
    const string Fichier = "mission.txt";

    // === FONCTION FOURNIE - NE PAS MODIFIER ===
    // Teste UN seul PIN.
    // Renvoie le contenu du fichier si le PIN est bon, sinon null.
    static string? TesterPin(string pin)
    {
        try
        {
            using var archive = new ZipFile(CheminZip) { Password = pin };
            var entree = archive.GetEntry(Fichier);
            using var flux = archive.GetInputStream(entree);
            using var lecteur = new StreamReader(flux);
            return lecteur.ReadToEnd();
        }
        catch
        {
            // Mauvais PIN (ou fichier illisible) : on ne plante pas, on renvoie null.
            return null;
        }
    }

    // ============================================================
    // === A TOI DE JOUER : ecris l'algorithme ici ===
    //
    // But : tester tous les PIN de 0000 a 9999 en appelant TesterPin(pin).
    //
    //   1) fabrique le PIN a 4 chiffres (ex : 7 -> "0007")  avec  i.ToString("D4")
    //   2) appelle  TesterPin(pin)
    //   3) si le resultat n'est PAS null -> tu as trouve : return (pin, resultat);
    //   4) si aucun PIN ne marche apres la boucle : return null;
    // ============================================================
    static (string pin, string contenu)? TrouverPin()
    {
        // TODO : ecris la boucle ici.
        return null;
    }

    static void Main()
    {
        var resultat = TrouverPin();

        if (resultat is null)
        {
            Console.WriteLine("Aucun PIN trouve.");
            return;
        }

        Console.WriteLine("PIN trouve : " + resultat.Value.pin);
        Console.WriteLine(resultat.Value.contenu);
    }
}
