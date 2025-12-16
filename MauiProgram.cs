using LibreaXamarinFinal.Data;
using LibreaXamarinFinal.Views;
using Microsoft.Extensions.Logging;
using System.IO;
using Microsoft.Maui.Storage;

namespace LibreaXamarinFinal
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
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "entries.db3");
            builder.Services.AddSingleton(s => new EntryDatabase(dbPath));

            builder.Services.AddSingleton<MainPage>();

            return builder.Build();
        }
    }
}