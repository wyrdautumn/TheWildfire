using System.Security.Cryptography;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using TheWildfire.TheWildfireCode.Extensions;

namespace TheWildfire.TheWildfireCode.Interop;

public class WildfireCookieCursorPatch
{
    // I originally copied this patch from Seth's Alchemist codebase, though I suspect that version was in some significant part vibecoded.
    // I couldn't help feeling a little hypocritical about that, and it really bothered me how... unnecessarily convoluted and hard to follow the code was.
    // So I've refactored it by hand and if nothing else I think it's easier to follow.

    [HarmonyPatch(typeof(NMainMenu), "_Ready")]
    public static class ExportCookie
    {
        public static void Prefix()
        {
            Mod? cursor = ModManager.GetLoadedMods().FirstOrDefault(m => m.manifest?.id == "CookieCursor");
            if (cursor == null)
                return;
            string folder = cursor.path + "/Cursors/thewildfire";
            string file = $"{folder}/icon.png";
            string stamp = $"{folder}/icon.thewildfire";
            string cookie = "yummy_cookie_wildfire.png".BigRelicImagePath();
            Image? png = ResourceLoader.Load<Texture2D>(cookie)?.GetImage();
            if (png == null)
                return;
            if (png.IsCompressed())
                png.Decompress();
            byte[] saveFile = png.SavePngToBuffer();
            string hash = Convert.ToHexString(SHA256.HashData(saveFile));
            if (File.Exists(file))
            {
                string? check = File.Exists(stamp) ? File.ReadAllText(stamp).Trim() : null;
                if (check == null)
                    return;
                if (check == hash)
                    return;
                if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))) != check)
                    return;
            }
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(file, saveFile);
            File.WriteAllText(stamp, hash);
        }
    }
}