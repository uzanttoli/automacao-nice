using OpenQA.Selenium.Chrome;

namespace PyxisNice.Utils
{
    public static class ChromeOptionsHelper
    {
        public static ChromeOptions GetChromeOptions(string downloadDirectory)
        {
            var options = new ChromeOptions();

            // Verifique se o diretório de download existe e tem permissões de gravação
            if (!Directory.Exists(downloadDirectory))
            {
                Directory.CreateDirectory(downloadDirectory);
            }

            options.AddUserProfilePreference("download.default_directory", downloadDirectory);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("download.directory_upgrade", true);
            options.AddUserProfilePreference("safebrowsing.enabled", true);
            options.AddUserProfilePreference("profile.default_content_setting_values.automatic_downloads", 1);
            options.AddUserProfilePreference("profile.content_settings.exceptions.automatic_downloads.*.setting", 1);
            options.AddUserProfilePreference("profile.default_content_setting_values.popups", 0);
            options.AddUserProfilePreference("profile.content_settings.exceptions.popups.*.setting", 0);
            options.AddUserProfilePreference("disable-popup-blocking", "true");
            options.AddUserProfilePreference("profile.default_content_setting_values.media_stream_mic", 2);
            options.AddUserProfilePreference("profile.default_content_setting_values.media_stream_camera", 2);

            return options;
        }
    }
}
