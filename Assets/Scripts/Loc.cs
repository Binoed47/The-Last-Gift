using System;

public enum Language
{
    RU,
    EN
}

public static class Loc
{
    public static Language Current { get; private set; } = Language.RU;
    public static event Action OnLanguageChanged;

    public static void ToggleLanguage()
    {
        Current = Current == Language.RU ? Language.EN : Language.RU;
        OnLanguageChanged?.Invoke();
    }

    public static string T(string ru, string en)
    {
        return Current == Language.RU ? ru : en;
    }

    public static string LanguageLabel()
    {
        return Current == Language.RU ? "Язык: RU / EN" : "Language: EN / RU";
    }
}
