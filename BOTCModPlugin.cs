using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BOTCMod.TroubleBrewing;
using BOTCMod.CustomOptions;
using BOTCMod.Enums;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Reactor;
using Reactor.Utilities.Extensions;
using System;
using System.Reflection;
using UnityEngine;

namespace BOTCMod;

[BepInAutoPlugin]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
public partial class BOTCModPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);

    public ConfigEntry<string> ConfigName { get; private set; }

    private static DLoadImage _iCallLoadImage;

    public override void Load()
    {
        Harmony.PatchAll();
        AllOptions.GetOptions();

        SkeldAdmin = CreateSprite("BOTCMod.Assets.SkeldAdmin.png");
        MiraAdmin = CreateSprite("BOTCMod.Assets.MiraAdmin.png");
        PolusAdmin = CreateSprite("BOTCMod.Assets.PolusAdmin.png");
        AirshipAdmin = CreateSprite("BOTCMod.Assets.AirshipAdmin.png");
        SlayerShot = CreateSprite("BOTCMod.Assets.Crosshair.png");
    }

    public static Sprite CreateSprite(string name)
    {
        var pixelsPerUnit = 100f;
        var pivot = new Vector2(0.5f, 0.5f);

        var assembly = Assembly.GetExecutingAssembly();
        var tex = new Texture2D(0, 0, TextureFormat.RGBA32, Texture.GenerateAllMips, false, IntPtr.Zero);
        var imageStream = assembly.GetManifestResourceStream(name);
        var img = imageStream.ReadFully();

        _iCallLoadImage ??= IL2CPP.ResolveICall<DLoadImage>("UnityEngine.ImageConversion::LoadImage");
        var il2CPPArray = (Il2CppStructArray<byte>) img;
        _iCallLoadImage.Invoke(tex.Pointer, il2CPPArray.Pointer, true);

        tex.DontDestroy();
        var sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), pivot, pixelsPerUnit);
        sprite.DontDestroy();
        return sprite;
    }

    private delegate bool DLoadImage(IntPtr tex, IntPtr data, bool markNonReadable);

    [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
    public static class ChangeRole
    {
        public static void Postfix(PlayerControl __instance)
        {
            /*if (__instance == null) return;
            var localRole = RoleEnum.Slayer;
            if (__instance == PlayerControl.LocalPlayer)
            {
                if (__instance.Get() == null || __instance.Get().Char.TrueRole.RoleInst != localRole)
                {
                    PlayerManager.Register(__instance, localRole);
                }
            }
            else
            {
                if (__instance.Get() == null || !(__instance.Get().Char.TrueRole.RoleInst == RoleEnum.Virgin || __instance.Get().Char.TrueRole.RoleInst == RoleEnum.Imposter))
                {
                    PlayerManager.Register(__instance, RoleEnum.Virgin);
                    //((Butler)__instance.Get().Char).Master = PlayerControl.LocalPlayer;
                    if (__instance.PlayerId == 3) __instance.Get().Alignment = false;
                }
            }
            if (__instance != PlayerControl.LocalPlayer) __instance.cosmetics.nameText.text = __instance.Get().Char.TrueRole.Name;
            //__instance.cosmetics.nameText.color = __instance.Get().Alignment ? Role.goodColor : Role.badColor;
            //if (__instance == PlayerControl.LocalPlayer) __instance.cosmetics.nameText.text = __instance.Get().Char?.name2;*/
        }
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public class HUD
    {
        public static void Postfix(HudManager __instance)
        {
            PlayerControl.LocalPlayer.Get()?.HUD(__instance);
        }
    }

    public static Sprite SkeldAdmin;
    public static Sprite MiraAdmin;
    public static Sprite PolusAdmin;
    public static Sprite AirshipAdmin;
    public static Sprite SlayerShot;
}