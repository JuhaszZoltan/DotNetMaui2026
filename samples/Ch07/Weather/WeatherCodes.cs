namespace Weather;

// Az időjárás nemzetközi kódja (WMO) magyarul.
public static class WeatherCodes
{
    public static string Describe(int code)
    {
        return code switch
        {
            0 => "derült",
            1 or 2 => "kevés felhő",
            3 => "borult",
            45 or 48 => "köd",
            >= 51 and <= 57 => "szitálás",
            >= 61 and <= 67 => "eső",
            >= 71 and <= 77 => "havazás",
            >= 80 and <= 82 => "zápor",
            85 or 86 => "hózápor",
            >= 95 => "zivatar",
            // Az aláhúzás a „minden más” ág: ismeretlen kódnál sem dob kivételt.
            _ => "ismeretlen",
        };
    }
}
