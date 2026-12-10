using Module04_Fournisseurs_Achats_API_NET10.Controllers;
using Module04_Fournisseurs_Achats_API_NET10.Core;

namespace Module04_Fournisseurs_Achats_API_NET10.Views;

public sealed class MainView
{
    private readonly PurchaseController _controller;
    public MainView(PurchaseController controller) => _controller = controller;

    public void Run()
    {
        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("========================================================");
            Console.WriteLine("      SUPERMARKET MANAGEMENT - MODULE 04 / .NET 10");
            Console.WriteLine("          FOURNISSEURS ET APPROVISIONNEMENT");
            Console.WriteLine("========================================================");
            Console.WriteLine("1. Ouvrir le module Fournisseurs et Achats");
            Console.WriteLine("2. Afficher le catalogue des produits");
            Console.WriteLine("3. Afficher le stock");
            Console.WriteLine("4. Afficher les mouvements de stock");
            Console.WriteLine("0. Quitter");
            switch (ConsoleHelper.ReadMenuChoice())
            {
                case 1: _controller.Run(); break;
                case 2: _controller.ShowProducts(); ConsoleHelper.Pause(); break;
                case 3: _controller.ShowStock(); ConsoleHelper.Pause(); break;
                case 4: _controller.ShowMovements(); ConsoleHelper.Pause(); break;
                case 0: running = false; break;
                default: ConsoleHelper.WriteWarning("Choix invalide."); ConsoleHelper.Pause(); break;
            }
        }
        Console.WriteLine("Application terminée. À bientôt.");
    }
}
