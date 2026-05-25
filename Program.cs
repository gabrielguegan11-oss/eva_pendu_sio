using pendu;
using System;
using System.Reflection.PortableExecutable;
using System.Threading.Channels;


/// <summary>
/// Affiche un pendu en art ASCII.
/// La potence est toujours affichée et le corps du pendu s'affiche progressivement
/// quand le nombre d'érreurs augmente.
/// </summary>
/// <param name="erreurs">Le nombre d'érreurs qu'a fait l'utilisateur.</param>
void AffichePendu(int erreurs)
{
    string penduNum = @"
        --------------
        |        1
        |        1
        |       2 2
        |       222
        |      44355
        |        3
        |        3
        |       6 7
       /|\     6   7
      / | \
     /  |  \
    ~~~~~~~~~~~~~~~~~~~~~";
    string penduFinal = @"
        --------------
        |        |
        |        |
        |       / \
        |       \_/
        |      __|__
        |        |
        |        |
        |       / \
       /|\     /   \
      / | \
     /  |  \
    ~~~~~~~~~~~~~~~~~~~~~";
    for (int i = 0; i < penduNum.Length; i++)
    {
        if (int.TryParse(penduNum[i].ToString(), out int valPendu))
        {
            // penduNum[i] est un entier ayant pour valeur valPendu
            if (valPendu <= erreurs)
            {
                Console.Write(penduFinal[i]);
            }
        }
        else
        {
            // penduNum[i] n'est pas un entier
            Console.Write(penduFinal[i]);
        }

    }
    Console.WriteLine();

}

// Fonctions

void JouerPendu()
{
    int erreurs = 0;
    string secret = Dico.MotAleatoire();
    string etat = InitialiserEtat(secret);
    char lettre = ' ';
    while (etat != secret)
    {
        Console.WriteLine(etat);
        lettre = DemandeJoueur();
        //cas où la lettre n'est pas bonne
        if (etat == VerifieLettre(lettre, secret, etat))
        {
            erreurs++;
        }
        //nombre maximal d'erreurs atteint
        if (erreurs == 7)
        {
            Console.WriteLine($"Perdu, le mot était  {secret}");
            etat = secret;
        }
        etat = VerifieLettre(lettre, secret, etat);
        AffichePendu(erreurs);
    }
    if (erreurs < 7)
    {
        Console.WriteLine($"Trouvé ! le mot était {secret}");
    }
}

string InitialiserEtat(string secret)
{
    string etat = "";
    for (int i=0; i<secret.Length; i = i + 1)
    {
        etat = etat + ".";
    }
    return etat;
}

char DemandeJoueur()
{
    string lettre = "aaaaa";
    char[] characters = lettre.ToCharArray();
    while ((lettre.Length != 1) && (Char.IsLetter(characters[0])==true))
    {
        Console.WriteLine("Veuillez saisir une Lettre");
        lettre = Console.ReadLine();
        //converti en tableau uniquement si len(lettre) vaut 1 pour éviter  un tableau vide -> erreur
        if (lettre.Length == 1){
            characters = lettre.ToCharArray();
        }
    }
    return characters[0];
}

string RemplacePosition(string chaine, int position, char lettre)
{
    string motRemplace = chaine;
    motRemplace = motRemplace.Remove(position, 1);
    motRemplace =motRemplace.Insert(position, lettre.ToString());

    return motRemplace;
}

string VerifieLettre(char lettre, string secret, string etat)
{
    char[] tabSecret = secret.ToCharArray();
    //parcours le tableau et remplace etat si besoin
    for (int i = 0; i < secret.Length; i = i + 1)
    {
        if (tabSecret[i] == lettre)
        {
            etat = RemplacePosition(etat, i, lettre);
        }
    }
    return etat;
}
//  Lancer une partie :
JouerPendu();