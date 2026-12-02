namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "Epee", "Bouclier", "Hache", "Flamberge" };
        int[] itemQuantities = {1, 3, 4, 6};
        int[] itemValues = {20, 30, 40, 50 };
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemNames[i] + " " + itemQuantities[i] + " " + itemValues[i]);    
        }
        Console.WriteLine("Le nombre total de l'inventaire est de " + itemNames.Length);
        Console.WriteLine("La valeur totale de l'inventaire en pièce d'or est de " + ((itemValues[0] * itemQuantities[0]) + (itemValues[1] * itemQuantities[1]) + (itemValues[2] * itemQuantities[2]) + (itemValues[3] * itemQuantities[3]) + " pièces d'or !"));
        
    }
}