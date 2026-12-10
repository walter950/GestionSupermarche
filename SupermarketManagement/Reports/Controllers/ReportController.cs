using SupermarketManagement.Core;
using SupermarketManagement.Reports.Services.Interfaces;
using SupermarketManagement.Reports.Views;

namespace SupermarketManagement.Reports.Controllers;

public class ReportController
{
    private readonly IReportService _service;
    private readonly ReportView _view;
    public ReportController(IReportService service, ReportView view) { _service = service; _view = view; }
    public void Run()
    {
        bool running = true;
        while (running)
        {
            _view.ShowMenu(); int choice = InputHelper.ReadInt("Votre choix : ", 0, 7);
            DateTime now = DateTime.Now;
            switch (choice)
            {
                case 1: ShowPeriod(now.Date, now.Date.AddDays(1), "aujourd'hui"); break;
                case 2:
                    DateTime startWeek = now.Date.AddDays(-(((int)now.DayOfWeek + 6) % 7));
                    ShowPeriod(startWeek, startWeek.AddDays(7), "cette semaine"); break;
                case 3: ShowPeriod(new DateTime(now.Year, now.Month, 1), new DateTime(now.Year, now.Month, 1).AddMonths(1), "ce mois"); break;
                case 4:
                    DateTime monthStart = new(now.Year, now.Month, 1);
                    Console.WriteLine($"Nombre de ventes ce mois : {_service.GetSaleCount(monthStart, monthStart.AddMonths(1))}"); break;
                case 5: _view.DisplayTopProducts(_service.GetTopSellingProducts()); break;
                case 6: _view.DisplayLowStock(_service.GetLowStockProducts()); break;
                case 7: _view.DisplayCustomers(_service.GetLoyaltyRanking()); break;
                case 0: running = false; break;
            }
            if (running) InputHelper.Pause();
        }
    }
    private void ShowPeriod(DateTime start, DateTime end, string label)
    {
        Console.WriteLine($"Chiffre d'affaires {label} : {_service.GetRevenue(start, end):N0} FCFA");
        Console.WriteLine($"Nombre de ventes : {_service.GetSaleCount(start, end)}");
    }
}
