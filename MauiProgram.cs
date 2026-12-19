using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;


namespace AuraStay_MobilApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
               .ConfigureFonts(fonts =>
               {
                   fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                   fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                   // Inter aileleri
                   fonts.AddFont("Inter_18pt-Regular.ttf", "InterRegular");
                   fonts.AddFont("Inter_18pt-Medium.ttf", "InterMedium");
                   fonts.AddFont("Inter_18pt-SemiBold.ttf", "InterSemiBold");
                   fonts.AddFont("Inter_18pt-Bold.ttf", "InterBold");
                   fonts.AddFont("Inter_18pt-ExtraBold.ttf", "InterExtraBold");

                   // Material Symbols ikon fontu
                   fonts.AddFont("MaterialSymbolsOutlined-Regular.ttf", "MaterialSymbols");
               });



#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<AuraStay_MobilApp.Services.DatabaseService>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.RegisterPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.HomePage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.SearchPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.TripListPage>();

            builder.Services.AddTransient<AuraStay_MobilApp.Pages.SeatSelectionPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.PassengerInfoPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.PaymentPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.SplashPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.AccountLoadingPage>();
            builder.Services.AddTransient<AuraStay_MobilApp.Pages.LoginSuccessPage>();


#if WINDOWS
            builder.ConfigureLifecycleEvents(events =>
        {
            events.AddWindows(windows => windows.OnWindowCreated(window =>
            {
                var mauiWindow = window;
                var handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
                var id = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(handle);
                var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(id);

                // Telefon oranında sabit boyut (genişlik x yükseklik)
                appWindow.Resize(new Windows.Graphics.SizeInt32(400, 860));
            }));
        });
#endif


            return builder.Build();
        }
    }
}
