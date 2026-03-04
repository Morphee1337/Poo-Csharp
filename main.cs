using System;
using System.Collections.Generic;

namespace TP_GestionComptes_SIO
{
    class Compte
    {
        public string Numero;
        public string Nom;
        public double Solde;

        // PARTIE 15 : simplement l'affichage 
        public void Afficher()
        {
            Console.WriteLine($"{Numero} / {Nom} / {Solde} €");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // PARTIE 1, 2 & 3 : Création des comptes
            Compte compte1 = new Compte { Numero = "001", Nom = "Alex", Solde = 1000 };
            Compte compte2 = new Compte { Numero = "002", Nom = "Mina", Solde = 500 };
            Compte compte3 = new Compte { Numero = "003", Nom = "Sam", Solde = 1500 };

            List<Compte> listeComptes = new List<Compte> { compte1, compte2, compte3 };

            // PARTIE 4 : Affichage avec boucle
            Console.WriteLine("=== LISTE DES COMPTES ===");
            Console.WriteLine("Numéro / Nom / Solde");
            foreach (var c in listeComptes)
            {
                c.Afficher();
            }

            // PARTIE 5, 6 & 7 : Référence vs Copie
            Console.WriteLine("\n--- Test Référence (compte4 = compte1) ---");
            Compte compte4 = compte1;

            Console.WriteLine("Crédit de 500€ sur compte1...");
            Crediter(compte1, 500);
            Console.WriteLine($"Solde compte1 : {compte1.Solde}€ | Solde compte4 : {compte4.Solde}€");

            Console.WriteLine("Débit de 100€ sur compte4...");
            Debiter(compte4, 100);
            Console.WriteLine($"Solde compte1 : {compte1.Solde}€ | Solde compte4 : {compte4.Solde}€");

            // PARTIE 8 : Ce qu'on remarque
            Console.WriteLine("\n> REMARQUE : Contrairement aux structs, modifier compte4 modifie aussi compte1.");
            Console.WriteLine("> C'est parce qu'ils partagent la même RÉFÉRENCE (adresse mémoire).");

            // PARTIE 12 & 14 : Tests de transfert et découvert
            Console.WriteLine("\n--- Tests des opérations et découvert ---");
            Transferer(compte3, compte2, 200);
            Transferer(compte2, compte1, 2000); 
            Console.WriteLine("\nTest du découvert (-200€ max) sur Sam :");
            Debiter(compte3, 1450);
            compte3.Afficher();
            
            Debiter(compte3, 100);
            
            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }

        // PARTIE 9 & 10 : Méthodes de Crédit
        static void Crediter(Compte c, double montant)
        {
            if (montant <= 0)
            {
                Console.WriteLine("ERREUR : Le montant doit être positif.");
                return;
            }
            c.Solde += montant;
        }

        static bool Debiter(Compte c, double montant)
        {
            if (montant <= 0)
            {
                Console.WriteLine("ERREUR : Le montant du débit doit être positif.");
                return false;
            }
            // PARTIE 13 : Découvert autorisé
            if (c.Solde - montant < -200)
            {
                Console.WriteLine($"ERREUR : Débit refusé pour {c.Nom}. Limite de découvert (-200€) atteinte.");
                return false;
            }
            c.Solde -= montant;
            return true;
        }

        // PARTIE 11 : Méthode de transfert
        static void Transferer(Compte source, Compte destination, double montant)
        {
            // PARTIE 12 : Interdire transfert vers le même compte
            if (source == destination)
            {
                Console.WriteLine("ERREUR : Impossible de transférer sur le même compte.");
                return;
            }

            Console.WriteLine($"Tentative de transfert de {montant}€ de {source.Nom} vers {destination.Nom}...");
        
            if (Debiter(source, montant))
            {
                Crediter(destination, montant);
                Console.WriteLine("Transfert validé !");
            }
            else
            {
                Console.WriteLine("ERREUR : Transfert annulé (solde source insuffisant).");
            }
        }
    }
}