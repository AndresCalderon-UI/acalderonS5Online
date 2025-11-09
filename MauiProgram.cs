using Microsoft.Extensions.Logging;

namespace acalderonS5Online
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

            string dbPath = Utils.FileAccesHelper.GetFolderPath("PersonaBDD.db3");
            builder.Services.AddSingleton<Utils.PersonRepo>(s => ActivatorUtilities.CreateInstance<Utils.PersonRepo>(s, dbPath));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
