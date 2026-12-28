using System;
using System.Linq;
using System.Text.RegularExpressions;
using RimeLib.Animation;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// Tells from the names in the animation banks which action of a weapon a clip belongs to. The banks have no other
    /// record of it. Every weapon clip of the multiplayer weapons matches one of the patterns.
    /// </summary>
    internal static class WeaponActions
    {
        /// <summary>The first pattern that matches decides.</summary>
        private static readonly (Regex Pattern, string Id)[] c_Actions =
        [
            (new("WeaponAssembler"), "customize"),
            (new("Throw_In|Throw_.*FireIn|^FireStart$"), "throwStart"),
            (new("Throw_Release|Throw_.*FireRelease|^FireRelease$"), "throwRelease"),
            (new("Reload_?ClipEmpty|ClipEmpty_Reload"), "reloadEmpty"),
            (new("Reload"), "reload"),
            (new("_to_Main"), "toWeapon"),
            (new("_to_M"), "toAttachment"),
            (new("ZoomPose"), "aim"),
            (new("ZoomIn"), "aimStart"),
            (new("ZoomOut"), "aimEnd"),
            (new("Iron[Ss]ightFireStart"), "aimedFireStart"),
            (new("IronSightFireEnd"), "aimedFireEnd"),
            (new("ZoomFire|IronSightFire"), "aimedFire"),
            (new("Bolt[Aa]ction"), "cycle"),
            (new("PoseFireIdle"), "fireIdle"),
            (new("SprintDeltaChooser"), "sprintMovement"),
            (new("SprintPose"), "sprint"),
            (new("Un[Dd]eploy"), "unequip"),
            (new("Deploy"), "equip"),
            (new("FireEnd"), "fireEnd"),
            (new("Fire"), "fire"),
            (new("Melee"), "melee"),
            (new("ThrowExpl"), "throw"),
            (new("_IdleChooser"), "idleMovement"),
            // The movement state flow enters its SneakNode when the soldier moves while he crouches.
            (new("SneakDelta"), "crouchWalk"),
            (new("CrawlFwd"), "crawlForward"),
            (new("CrawlBwd"), "crawlBack"),
            (new("CrawlLeft"), "crawlLeft"),
            (new("CrawlRight"), "crawlRight"),
            (new("ProneToStand"), "getUp"),
            (new("Vault"), "vault"),
            (new("Pose"), "idle")
        ];

        /// <summary>
        /// The soldier's movement in first person, which weapons share. The motions while aiming are not among them, because
        /// the game adds those to another pose.
        /// </summary>
        private static readonly (Regex Pattern, string Id)[] c_Movements =
        [
            (new("RunDelta"), "walk"),
            (new("SneakDelta"), "crouchWalk"),
            (new("SprintDelta"), "sprintMovement"),
            (new("CrawlFwd"), "crawlForward"),
            (new("CrawlBwd"), "crawlBack"),
            (new("CrawlLeft"), "crawlLeft"),
            (new("CrawlRight"), "crawlRight"),
            (new("ProneShuffle"), "proneTurn"),
            (new("JumpIn"), "jump"),
            (new("JumpOut"), "land"),
            (new("VaultUp"), "vaultUp"),
            (new("VaultOverHigh"), "vaultOverHigh"),
            (new("Vault(Over)?Low"), "vaultOverLow"),
            (new("StandToCrouch"), "crouchDown"),
            (new("CrouchToStand"), "standUp"),
            (new("SprintToProne"), "dive"),
            (new("StandToProne"), "lieDown"),
            (new("ProneToStand"), "getUp"),
            (new("^GunDown_"), "lowered")
        ];

        private static readonly (Regex Pattern, string Id)[] c_Attachments =
        [
            (new("M26"), "m26"),
            (new("M320"), "m320"),
            (new("Bipod", RegexOptions.IgnoreCase), "bipod"),
            (new("FG"), "foregrip")
        ];

        private static readonly Regex c_Stance = new("Stand|Crouch|Prone|Crawl(?!Fwd|Bwd|Left|Right)");

        /// <summary>The words for the ids above, and for throwHold, which no name in the banks tells.</summary>
        public static WeaponWords English { get; } = new(
            new()
            {
                ["idle"] = "Hold",
                ["idleMovement"] = "Hold, movement",
                ["equip"] = "Take out",
                ["unequip"] = "Put away",
                ["sprint"] = "Sprint",
                ["fire"] = "Fire",
                ["fireEnd"] = "Fire, end",
                ["fireIdle"] = "Hold while firing",
                ["melee"] = "Melee attack",
                ["throw"] = "Throw",
                ["cycle"] = "Cycle the action",
                ["reload"] = "Reload",
                ["reloadEmpty"] = "Reload, empty",
                ["aimStart"] = "Aim, start",
                ["aim"] = "Aim",
                ["aimEnd"] = "Aim, end",
                ["aimedFireStart"] = "Fire while aiming, start",
                ["aimedFire"] = "Fire while aiming",
                ["aimedFireEnd"] = "Fire while aiming, end",
                ["throwStart"] = "Throw, start",
                ["throwHold"] = "Throw, hold",
                ["throwRelease"] = "Throw, release",
                ["toAttachment"] = "Switch to the attachment",
                ["toWeapon"] = "Switch to the weapon",
                ["customize"] = "Customize screen",
                ["sprintMovement"] = "Sprint, movement",
                ["walk"] = "Walk",
                ["crouchWalk"] = "Walk crouched",
                ["crawlForward"] = "Crawl forward",
                ["crawlBack"] = "Crawl back",
                ["crawlLeft"] = "Crawl left",
                ["crawlRight"] = "Crawl right",
                ["proneTurn"] = "Turn while prone",
                ["jump"] = "Jump",
                ["land"] = "Land",
                ["vault"] = "Vault",
                ["vaultUp"] = "Vault, up",
                ["vaultOverHigh"] = "Vault, over high",
                ["vaultOverLow"] = "Vault, over low",
                ["crouchDown"] = "Crouch down",
                ["standUp"] = "Stand up",
                ["lieDown"] = "Lie down",
                ["getUp"] = "Get up",
                ["dive"] = "Dive from a sprint",
                ["lowered"] = "Weapon lowered",
            },
            new() { ["m26"] = "Underslung shotgun", ["m320"] = "Grenade launcher", ["bipod"] = "Bipod", ["foregrip"] = "Foregrip" },
            [.. c_Movements.Select(p_Movement => p_Movement.Id), "vault"]);

        public static (string? Action, string? Attachment, string? Stance) Of(string p_Chooser, string p_Clip)
        {
            // 3P_Wep_Customize_NoAddon_Chooser and the ones for the attachments hold sprint poses.
            var s_IsMisnamed = p_Chooser.Contains("_Customize_") && !p_Chooser.Contains("WeaponAssembler");
            var s_Action = (s_IsMisnamed ? null : Find(c_Actions, p_Chooser)) ?? Find(c_Actions, p_Clip);
            var s_Stance = c_Stance.Match(p_Chooser) is { Success: true } s_Match ? s_Match : c_Stance.Match(p_Clip);

            return (s_Action, Find(c_Attachments, p_Chooser), s_Stance.Success ? s_Stance.Value.ToLowerInvariant() : null);
        }

        /// <summary>The movement that a chooser of a weapon class plays, or null for a clip that is not offered.</summary>
        public static string? Movement(string p_Chooser, string p_Clip) => p_Clip.Contains("zoom", StringComparison.OrdinalIgnoreCase) ? null : Find(c_Movements, p_Chooser);

        /// <summary>True for a movement that is one pose. The other single poses, such as an empty one, are no movement.</summary>
        public static bool IsMovementPose(string p_Clip) => p_Clip.EndsWith("GunDownPose", StringComparison.Ordinal);

        /// <summary>True for the movements of a soldier who lies on the ground.</summary>
        public static bool IsCrawl(string? p_Movement) => p_Movement is "crawlForward" or "crawlBack" or "crawlLeft" or "crawlRight";

        private static string? Find((Regex Pattern, string Id)[] p_Names, string p_Text) =>
            p_Names.FirstOrDefault(p_Name => p_Name.Pattern.IsMatch(p_Text)).Id;
    }
}
