namespace AuraStay_MobilApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("RegisterPage", typeof(AuraStay_MobilApp.Pages.RegisterPage));
            Routing.RegisterRoute("SearchPage", typeof(AuraStay_MobilApp.Pages.SearchPage));
            Routing.RegisterRoute("TripListPage", typeof(AuraStay_MobilApp.Pages.TripListPage));
            Routing.RegisterRoute("SeatSelectionPage", typeof(Pages.SeatSelectionPage));
            Routing.RegisterRoute("PassengerInfoPage", typeof(Pages.PassengerInfoPage));
            Routing.RegisterRoute("PaymentPage", typeof(Pages.PaymentPage));

        }
    }
}