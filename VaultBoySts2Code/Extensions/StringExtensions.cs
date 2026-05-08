using Godot;

namespace VaultBoySts2.VaultBoySts2Code.Extensions;

// Mostly utilities to get asset paths.
// The code here has been adjusted accordingly by Chat-GPT.
public static class StringExtensions {
    
    private static string ResJoin(params string[] parts) {
        return string.Join("/", parts.Select(p => p.Trim('/', '\\')));
    }

    private static string FindAssetPath(string folderPath,string fileName,string fallbackFileName,string logLabel) {
        var fullPath=ResJoin(folderPath,fileName);

        if(ResourceLoader.Exists(fullPath)) {
            return fullPath;
        }

        var fallbackPath=ResJoin(folderPath,fallbackFileName);

        MainFile.Logger.Info($"Could not find {logLabel}: {fullPath}");
        return fallbackPath;
    }

    public static string ImagePath(this string path) {
        return ResJoin(MainFile.ResPath,"images",path);
    }

    public static string CardImagePath(this string path) {
        return FindAssetPath(
            ResJoin(MainFile.ResPath,"images","card_portraits"),
            path,
            "card.png",
            "card image path"
        );
    }

    public static string BigCardImagePath(this string path) {
        return FindAssetPath(
            ResJoin(MainFile.ResPath,"images","card_portraits","big"),
            path,
            "card.png",
            "big card image path"
        );
    }

    public static string PowerImagePath(this string path) {
        return FindAssetPath(
            ResJoin(MainFile.ResPath,"images","powers"),
            path,
            "power.png",
            "power image path"
        );
    }

    public static string BigPowerImagePath(this string path) {
        return FindAssetPath(
            ResJoin(MainFile.ResPath,"images","powers","big"),
            path,
            "power.png",
            "big power image path"
        );
    }

    public static string RelicImagePath(this string path) {
        return FindAssetPath(
            ResJoin(MainFile.ResPath,"images","relics"),
            path,
            "relic.png",
            "relic image path"
        );
    }

    public static string BigRelicImagePath(this string path) {
        return FindAssetPath(
            ResJoin(MainFile.ResPath,"images","relics","big"),
            path,
            "relic.png",
            "big relic image path"
        );
    }

    public static string CharacterUiPath(this string path) {
        return ResJoin(MainFile.ResPath,"images","charui",path);
    }
    
}