using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// The parts of the sound system Battlefield 4's sounds refer to that Battlefield 3 has its own of: the buses of the master patch, which the
/// engine plays and compares sounds' buses against, the mix groups and scopes of the one mixer and audio system it loads,
/// and the mixers' parameters. Matched by name; by partition of both games, then instance of both games.
/// </summary>
internal static class WarsawToVeniceSounds
{
    public static IEnumerable<KeyValuePair<(GUID, GUID), (GUID, GUID)>> References()
    {
        foreach (var (s_From, s_To, s_Instances) in s_Partitions)
        foreach (var (s_Source, s_Target) in s_Instances)
            yield return new((new GUID(s_From), new GUID(s_Source)), (new GUID(s_To), new GUID(s_Target)));
    }

    private static readonly (string From, string To, (string From, string To)[] Instances)[] s_Partitions =
    [
        // sound/audiosystem
        ("0ddf7c04-9ea3-11dd-8413-9752fc5e9f27", "0ddf7c04-9ea3-11dd-8413-9752fc5e9f27",
        [
            ("0ddf7c05-9ea3-11dd-8413-9752fc5e9f27", "0ddf7c05-9ea3-11dd-8413-9752fc5e9f27"), // Sound/AudioSystem
            ("875c6436-b7d8-4520-9781-a067ce2b0050", "875c6436-b7d8-4520-9781-a067ce2b0050"), // AI_Enemy_Weapon_Scope
            ("c371f584-1f8e-4c73-89db-901c13a95f0f", "c371f584-1f8e-4c73-89db-901c13a95f0f"), // AI_Friendly_Weapon_Scope
            ("ae10ffe9-d74e-471a-8191-783543dd5ca2", "ae10ffe9-d74e-471a-8191-783543dd5ca2"), // AI_Vehicles
            ("25e83f1d-3e60-4a8b-bd61-b319e9e3e6a6", "25e83f1d-3e60-4a8b-bd61-b319e9e3e6a6"), // Ambient Effect Static
            ("f38fdd1c-ed85-4cdf-92ba-ffcf2ad43a49", "f38fdd1c-ed85-4cdf-92ba-ffcf2ad43a49"), // Ambient Effects WindGusts
            ("8f8e35ad-69e4-4d7e-93c1-834a328f56fe", "8f8e35ad-69e4-4d7e-93c1-834a328f56fe"), // Ambient Object
            ("1bfc3b34-c1f9-45c9-befb-3fb662ecb8ed", "1bfc3b34-c1f9-45c9-befb-3fb662ecb8ed"), // Big_world_scope
            ("a0eb1db5-b91b-45d8-871c-919879832535", "a0eb1db5-b91b-45d8-871c-919879832535"), // Buillet_Impact_1P
            ("840783b6-90ed-4d56-b768-49cfe330c03c", "840783b6-90ed-4d56-b768-49cfe330c03c"), // Bullet_Flyby_Important_Scope
            ("de6265c3-d58f-41d1-891f-4d9706185858", "de6265c3-d58f-41d1-891f-4d9706185858"), // Bullet_Flyby_Standard_Scope
            ("b52f34d2-550e-4c78-a31a-e0a0c62c0020", "b52f34d2-550e-4c78-a31a-e0a0c62c0020"), // Bullet_Impact_Scope
            ("4a357c6d-e840-41f3-a454-a6aaa2045e0c", "4a357c6d-e840-41f3-a454-a6aaa2045e0c"), // Bullet_impact_soldier
            ("79aa160d-0cf7-4cb3-a470-baee74542ffc", "79aa160d-0cf7-4cb3-a470-baee74542ffc"), // Death_Scream_Scope
            ("f4fd2514-eb65-4bde-844f-5ecad1bbbc3c", "f4fd2514-eb65-4bde-844f-5ecad1bbbc3c"), // Destruction_big_scope
            ("8714aca7-815e-48ff-8ab9-1cad4d57ec61", "8714aca7-815e-48ff-8ab9-1cad4d57ec61"), // Destruction_small_scope
            ("48c9b75d-5a4e-417e-bfaa-ae68db72e9f3", "48c9b75d-5a4e-417e-bfaa-ae68db72e9f3"), // Explosion_Scope
            ("d067f1c1-81d9-42f5-925c-bf293f82f765", "48c9b75d-5a4e-417e-bfaa-ae68db72e9f3"), // Explosion_Vehicles_Scope -> Explosion_Scope
            ("245b999b-f662-4dbf-9905-949634c768b7", "245b999b-f662-4dbf-9905-949634c768b7"), // Fire_Big_Scope
            ("28fa5c6a-f21b-47b3-a337-668ec78bae92", "28fa5c6a-f21b-47b3-a337-668ec78bae92"), // Fire_Small_Scope
            ("ebe67b5c-c17c-4594-b264-892063648b8e", "ebe67b5c-c17c-4594-b264-892063648b8e"), // Glass_Debris_Scope
            ("b54aa496-0557-4e40-9238-3dd856477c08", "b54aa496-0557-4e40-9238-3dd856477c08"), // Particle_Tail_Scope
            ("1a496e05-214b-46c1-8b38-63a0fc2a44b8", "1a496e05-214b-46c1-8b38-63a0fc2a44b8"), // PhysicsObjects
            ("c2fb8d52-6a02-46ab-a7ca-3fdb744e6dbb", "c2fb8d52-6a02-46ab-a7ca-3fdb744e6dbb"), // Ragdoll_Scope
            ("4cf5841b-14e4-4412-ac0e-28bb717dc51f", "4cf5841b-14e4-4412-ac0e-28bb717dc51f"), // SoldierExtra_Movement_Scope
            ("0b4723bc-f8f7-40fe-90c9-c199e0a76b3f", "0b4723bc-f8f7-40fe-90c9-c199e0a76b3f"), // Soldier_Footstep_Scope
            ("f19d8246-10c6-4abf-abb8-e0627451b77e", "f19d8246-10c6-4abf-abb8-e0627451b77e"), // Soldier_Movement_MP_Scope
            ("d0ceb8e5-e992-4bf4-b625-12a23864f6b0", "d0ceb8e5-e992-4bf4-b625-12a23864f6b0"), // Soldier_Movement_Scope
            ("5dda57ef-26df-4ae6-8bc9-c544d39e4390", "5dda57ef-26df-4ae6-8bc9-c544d39e4390"), // Tree_Destruction_Scope
            ("3cca0f2e-b0d1-4056-91dd-d3654d1f7bac", "3cca0f2e-b0d1-4056-91dd-d3654d1f7bac"), // UI_Scope
            ("c4b22ae4-bd02-40af-b751-ef8c8835c956", "c4b22ae4-bd02-40af-b751-ef8c8835c956"), // Weapon_Looping_Big_Scope
            ("b99509a5-3072-43c9-b066-bdf9a62be616", "b99509a5-3072-43c9-b066-bdf9a62be616"), // Weapon_Looping_Small_Scope
            ("34914e4a-0692-407a-9817-2da50e271eb1", "34914e4a-0692-407a-9817-2da50e271eb1"), // Weapon_Singleshot_Scope
            ("1589b5b5-95e1-4ffe-aacd-360652cc9f12", "1589b5b5-95e1-4ffe-aacd-360652cc9f12"), // Weapon_Sniper_Scope
        ]),
        // sound/mixersystem
        ("4705f56e-73e8-11df-b364-a6a8deb4f741", "4705f56e-73e8-11df-b364-a6a8deb4f741",
        [
            ("b4903498-fa29-4aea-bb6d-5c7314df206e", "b4903498-fa29-4aea-bb6d-5c7314df206e"), // 50cal
            ("c3edbce1-23a0-4f46-9817-c05ff81a410c", "c3edbce1-23a0-4f46-9817-c05ff81a410c"), // AI_Weapons
            ("067b1113-724b-4d11-990c-0e72a850ce5e", "067b1113-724b-4d11-990c-0e72a850ce5e"), // Air
            ("822db9e7-e916-462e-bcfa-3b9ceaf2cb62", "822db9e7-e916-462e-bcfa-3b9ceaf2cb62"), // All
            ("e1147279-c5e7-4532-b881-9d07dba9bdcd", "192de6a1-a06f-4ad2-811b-a3b7e64a39f0"), // AmbientSpots -> Ambients
            ("ec18d94d-5e03-4e15-a733-8a317d8e4ba8", "ec18d94d-5e03-4e15-a733-8a317d8e4ba8"), // AmbientVO
            ("192de6a1-a06f-4ad2-811b-a3b7e64a39f0", "192de6a1-a06f-4ad2-811b-a3b7e64a39f0"), // Ambients
            ("6d8bb197-6574-4e9b-921f-da59acf45e8b", "6d8bb197-6574-4e9b-921f-da59acf45e8b"), // Barrel_Metal
            ("f35e6422-f4db-4dae-aad7-96ec658386d7", "f35e6422-f4db-4dae-aad7-96ec658386d7"), // BigWorld
            ("49157972-7bfb-4fb5-bb0a-07b6ff286019", "49157972-7bfb-4fb5-bb0a-07b6ff286019"), // Bullet_FlyBys
            ("73fd6043-e6b6-44fe-b716-86f7d9ac2cc6", "73fd6043-e6b6-44fe-b716-86f7d9ac2cc6"), // Bullet_Impacts
            ("07c80a12-d058-40fa-8457-3dd498ad6092", "07c80a12-d058-40fa-8457-3dd498ad6092"), // Bush
            ("0b2dc157-f036-4668-b3cb-3a5ba5987714", "0b2dc157-f036-4668-b3cb-3a5ba5987714"), // COOP06VehicleWeapons
            ("748d673c-53fe-4e27-bcfd-1a19d067a4ac", "748d673c-53fe-4e27-bcfd-1a19d067a4ac"), // Ceramic
            ("8609cfff-3cb8-4085-95d0-5f0598a2f945", "8609cfff-3cb8-4085-95d0-5f0598a2f945"), // Character
            ("a5f0bfde-1f87-4547-b74e-11f3d4a7b13b", "a5f0bfde-1f87-4547-b74e-11f3d4a7b13b"), // CinematicMusic
            ("bcea8b1a-6a1e-4806-ad0b-403a07983074", "bcea8b1a-6a1e-4806-ad0b-403a07983074"), // Clothing
            ("a9f381c7-bb72-4f0e-bd4b-35ecf299287b", "a9f381c7-bb72-4f0e-bd4b-35ecf299287b"), // Concrete
            ("7c362cb2-9754-4fc9-a683-02298cb30f89", "7c362cb2-9754-4fc9-a683-02298cb30f89"), // Cutscenes
            ("dfe69adc-022e-4bec-926a-23dc8ce3435a", "dfe69adc-022e-4bec-926a-23dc8ce3435a"), // CutscenesNoSlomo
            ("ec6da679-5cb9-4761-966c-a5c5466fe77f", "ec6da679-5cb9-4761-966c-a5c5466fe77f"), // Damage
            ("166dc7e0-8dfa-41a0-968d-fad26a58cdee", "166dc7e0-8dfa-41a0-968d-fad26a58cdee"), // DeathScreams
            ("e331feba-ed35-4b3b-ab3a-90d8353701e0", "e331feba-ed35-4b3b-ab3a-90d8353701e0"), // Dirt
            ("b1b2b63b-3508-4424-83fd-c284a507ef57", "b1b2b63b-3508-4424-83fd-c284a507ef57"), // Equipment
            ("ecfe754d-bcbb-40c6-9ac7-c60527d14831", "ecfe754d-bcbb-40c6-9ac7-c60527d14831"), // Explosions
            ("80d095e9-8c9b-4dfd-9f0f-5bed318ef93d", "80d095e9-8c9b-4dfd-9f0f-5bed318ef93d"), // FX
            ("12e62d04-f5b1-4292-bda4-69b3f052ecc1", "12e62d04-f5b1-4292-bda4-69b3f052ecc1"), // Fire
            ("07e02c7a-b09a-445f-92b4-a46e2e77620d", "07e02c7a-b09a-445f-92b4-a46e2e77620d"), // Game
            ("ede9d9d6-93fe-4205-bd1b-47fad935f7f9", "ede9d9d6-93fe-4205-bd1b-47fad935f7f9"), // Generic_Materials
            ("aab8cdf7-5c7e-40de-a782-aa338ec4a580", "aab8cdf7-5c7e-40de-a782-aa338ec4a580"), // Glass
            ("ae0991f8-83e2-484f-89a7-e6027354144a", "ae0991f8-83e2-484f-89a7-e6027354144a"), // HUD
            ("b40b3447-87b4-4dd7-947d-3aea1263e4c4", "b40b3447-87b4-4dd7-947d-3aea1263e4c4"), // Hand_Grenade
            ("8a4c77b2-5555-490e-b120-549d493f4f23", "8a4c77b2-5555-490e-b120-549d493f4f23"), // Handheld
            ("643e5003-f171-4a2f-92f8-9cf9ac35114a", "643e5003-f171-4a2f-92f8-9cf9ac35114a"), // Handheld_Weapons
            ("72110f8a-7c68-4b64-b8df-05266d578a5a", "72110f8a-7c68-4b64-b8df-05266d578a5a"), // InWorldMusic
            ("01a577e6-7164-422e-8338-b5674e2502f6", "01a577e6-7164-422e-8338-b5674e2502f6"), // InWorldVO
            ("b1a49ff2-431b-48f1-9be2-f5a6583cc8ff", "b1a49ff2-431b-48f1-9be2-f5a6583cc8ff"), // InworldUI
            ("86b35561-2471-4190-8cfc-4bc831243157", "86b35561-2471-4190-8cfc-4bc831243157"), // KA52_Hokum
            ("870e9ecd-0edf-4417-9604-c0f3c0952945", "870e9ecd-0edf-4417-9604-c0f3c0952945"), // Land
            ("16c60393-4e0d-4e4d-b7d1-21f2459e3dd7", "16c60393-4e0d-4e4d-b7d1-21f2459e3dd7"), // LaserGuidedBomb
            ("eec4992e-bf92-4567-8c35-afa949e60d41", "eec4992e-bf92-4567-8c35-afa949e60d41"), // MAOISM
            ("b88c8a08-ec38-414f-9aa0-1222eb33a301", "b88c8a08-ec38-414f-9aa0-1222eb33a301"), // Man_Down_State
            ("017c08e8-eb89-4a25-bbf2-bb2862951da2", "017c08e8-eb89-4a25-bbf2-bb2862951da2"), // Melee_impacts
            ("df40df11-81dd-47a2-a693-b5818539a747", "df40df11-81dd-47a2-a693-b5818539a747"), // MenuSounds
            ("9abf2124-032f-4588-a28c-476e2cca07d2", "9abf2124-032f-4588-a28c-476e2cca07d2"), // Metal_Plate
            ("b78fbdd9-d3d2-4d87-8c6f-a8be53c608a2", "b78fbdd9-d3d2-4d87-8c6f-a8be53c608a2"), // Metal_Plate
            ("f1648ce5-7c3c-491e-abb4-4d4a1ea9aee1", "f1648ce5-7c3c-491e-abb4-4d4a1ea9aee1"), // Metal_Pole
            ("acb49dbb-f382-4e12-9aa9-d6a2453482b4", "acb49dbb-f382-4e12-9aa9-d6a2453482b4"), // Metal_Solid
            ("4054deb4-68d5-4502-b8a9-3bb141d64df0", "4054deb4-68d5-4502-b8a9-3bb141d64df0"), // Missile_Launcher
            ("d607a68e-2a82-42ce-bde8-3f2a2c69947e", "d607a68e-2a82-42ce-bde8-3f2a2c69947e"), // Music
            ("cb762e54-846d-4b47-8739-e7ec60b39ee1", "cb762e54-846d-4b47-8739-e7ec60b39ee1"), // NewTestWeapon
            ("0fd857f7-c8bc-4592-8341-b404368c9dca", "0fd857f7-c8bc-4592-8341-b404368c9dca"), // Particle_Tails_2
            ("a9f3f21d-5979-4077-b47b-041b4596d38d", "a9f3f21d-5979-4077-b47b-041b4596d38d"), // Plaster
            ("69228d7e-5dd5-4018-860d-776f4dfad7ab", "69228d7e-5dd5-4018-860d-776f4dfad7ab"), // PowerTool
            ("e16ed22b-ae64-413c-955b-32a598798bd5", "e16ed22b-ae64-413c-955b-32a598798bd5"), // Projectiles
            ("e139be2f-1dc8-4053-958f-a941eb9585ee", "e139be2f-1dc8-4053-958f-a941eb9585ee"), // RadioVO
            ("e9fe5f29-ba27-4a0d-9656-d755bdd51b28", "e9fe5f29-ba27-4a0d-9656-d755bdd51b28"), // Rock
            ("fc04a78b-9f68-4acd-ac55-70c80fa811c4", "fc04a78b-9f68-4acd-ac55-70c80fa811c4"), // ScriptedEvents
            ("73e17732-d1e4-4c75-a2af-272d3e38841d", "73e17732-d1e4-4c75-a2af-272d3e38841d"), // ScriptedVO
            ("098ace8a-15b0-42cd-b16b-caf740d5a388", "098ace8a-15b0-42cd-b16b-caf740d5a388"), // Shell_Casings
            ("8efc962f-3a4b-46aa-9cd6-ce706edc51ae", "8efc962f-3a4b-46aa-9cd6-ce706edc51ae"), // Silenced
            ("97d20130-f1f8-4448-be3f-111152f60d29", "97d20130-f1f8-4448-be3f-111152f60d29"), // Soldier_Body
            ("3853aeab-2a63-4465-8cf5-e5c9b55621a7", "3853aeab-2a63-4465-8cf5-e5c9b55621a7"), // SpecialMoves
            ("6d6a869a-f2c6-46f6-8ad2-c6b7f15f1454", "6d6a869a-f2c6-46f6-8ad2-c6b7f15f1454"), // Special_Objects
            ("0156fb10-51ce-4074-bfa5-eb7249cbdd83", "0156fb10-51ce-4074-bfa5-eb7249cbdd83"), // Stances&WeaponViews
            ("8d758587-7f06-40a5-b5e9-474aeed38e70", "8d758587-7f06-40a5-b5e9-474aeed38e70"), // Test_Jet
            ("237dd1c2-cc91-4869-9943-a0f72d215ee5", "237dd1c2-cc91-4869-9943-a0f72d215ee5"), // Tree
            ("4a53efde-d35e-4ce4-a468-fbd03ac7e60c", "4a53efde-d35e-4ce4-a468-fbd03ac7e60c"), // UI
            ("1269dc55-0bef-40cc-a684-fb5eb48f8aed", "1269dc55-0bef-40cc-a684-fb5eb48f8aed"), // VIP
            ("4d383b3b-5c6d-4c3c-9992-a664e003f319", "4d383b3b-5c6d-4c3c-9992-a664e003f319"), // VO
            ("3d8ab7e2-67d2-4083-b3b1-0fab4764d829", "3d8ab7e2-67d2-4083-b3b1-0fab4764d829"), // Vehicle_Tires
            ("fb6a7c03-996c-45e3-a328-edfc9050b816", "fb6a7c03-996c-45e3-a328-edfc9050b816"), // Vehicles
            ("73609911-530c-4d43-ba37-2c35e5c85ec4", "73609911-530c-4d43-ba37-2c35e5c85ec4"), // Vehicles
            ("44b25477-29ce-4b09-9bd8-b8b6065b9aed", "44b25477-29ce-4b09-9bd8-b8b6065b9aed"), // Warnings
            ("d7deea57-0a8a-4c87-b4f3-160bfd71aa20", "d7deea57-0a8a-4c87-b4f3-160bfd71aa20"), // Water
            ("34050503-985a-4f57-a473-9e53f7bf89e4", "34050503-985a-4f57-a473-9e53f7bf89e4"), // Weapons
            ("bcd8c675-cf5b-43f1-a6ba-f84725eb94e1", "bcd8c675-cf5b-43f1-a6ba-f84725eb94e1"), // Wood
            ("3a1d8c95-1633-405b-a963-f9369012f8d9", "3a1d8c95-1633-405b-a963-f9369012f8d9"), // Wood
            ("7da5094a-7c9b-4d77-a3a2-43646f440d8a", "7da5094a-7c9b-4d77-a3a2-43646f440d8a"), // World
            ("3f24e4b7-294d-47e0-a4d6-08f3ac5efa3a", "3f24e4b7-294d-47e0-a4d6-08f3ac5efa3a"), // WorldObjects
            ("28361b67-927a-4ec8-9d45-f3e0cd1873fd", "28361b67-927a-4ec8-9d45-f3e0cd1873fd"), // Wrench
            ("cf0c6882-6773-43b3-bfec-84d982d1e78a", "cf0c6882-6773-43b3-bfec-84d982d1e78a"), // shotgun
            ("38f03284-4843-4860-a3b9-f2df0ec37f7d", "38f03284-4843-4860-a3b9-f2df0ec37f7d"), // small_arms
            ("dff406fc-8c81-4450-b534-4e54f000cb87", "dff406fc-8c81-4450-b534-4e54f000cb87"), // stationary
            ("115e7c35-9db7-83d9-b9f0-0d8fcf6f6bfa", "115e7c35-9db7-83d9-b9f0-0d8fcf6f6bfa"), // Sound/MixerSystem
        ]),
        // sound/master
        ("1df3d4c0-835e-4b6c-96dd-b72fc098d9e6", "9bb16565-b31f-11de-a183-ed9d5e1a9f15",
        [
            ("a82d4271-cdf1-46b9-8b4b-ab3743b10297", "14706325-7045-4c3f-be6b-f6e8fee4d0e6"), // Dialog
            ("2e348aae-4e65-4caa-820d-ae767eebe23d", "84f7080e-f0bb-45fd-834f-2ae867d17175"), // DirectOut
            ("e205f924-8cfe-42af-a921-17fcfb74a904", "9384b910-4438-438a-a545-27a827308df0"), // GameMixAlt
            ("96df4bbd-5190-42e1-b346-6c2097bb0526", "b735bfcd-0afb-4210-8ca2-6f9c61989002"), // GameMixMain
            ("3a8bf968-bf71-4cca-b95c-8e23478d9109", "fcef9739-f135-4f90-9829-765512ce4a5e"), // LFE
            ("0f8b04d7-2262-4395-9ab8-9bce1d79a819", "49bdaefa-67e4-4781-9ef9-48569c55121b"), // LoadingMusic
            ("519e361f-19d5-4769-8170-d791143431fd", "dda9bec8-169a-433f-85b2-41419cdc29ec"), // Movies
            ("83fdf38b-8c5c-47b5-81ad-16dcef53e4b8", "8df9c7ba-5e20-462e-b93b-e7746a8c6afa"), // Music
            ("68907928-2885-457b-9d1a-e58e5f510d2a", "84003c1f-e9c7-4e29-bcb2-d37c49f59690"), // NarrVoice
            ("07b276bc-c047-4f28-881d-23221d662e54", "d72517d3-3816-421a-aca1-f75078942be9"), // Reverb
        ]),
        // sound/mixers/areatype_mixer
        ("15f26ff4-a466-4c64-af85-5ae673d1fab6", "25c2d8b9-c646-11df-b9ae-9ca04e55da18",
        [
            ("7b8a8493-0947-489c-8f41-62806012c5f5", "9b26c521-9af6-45f5-bb0f-2ac79a2655e7"), // 112616077
            ("00ebe3f5-dccb-4f49-8a3a-3e488f27b65c", "bef70ed1-3493-4c36-88b2-92f8e28e35ce"), // 1980168092
            ("2a85684e-0742-4bb5-9874-528bee8b88b3", "694209c9-a009-4831-80fc-2982c04d7f1f"), // 2174540754
            ("9a2efba3-ba35-4814-a9f2-0079f19788df", "4d029e85-2ab2-40b1-933a-ea0d71faa6bd"), // 219107215
            ("be5f2f78-0c1f-465b-8a8c-dec6da191852", "48f3ea5d-4c72-4bc8-a96a-9c6e4d015924"), // 2533070940
            ("8e7ca5b5-5c66-49c0-8e46-00709cdb0a3d", "167db568-e95f-4f69-b0f1-7d0471690539"), // 2594707284
            ("5ecfb18d-dc6f-4439-8280-0eb8c8daad47", "4d4c5059-a5af-4d06-893a-db768f789648"), // 3772263626
            ("d5256e7c-e83f-4afb-b3fb-fd491321e540", "e02aeb28-4fad-4746-aa5b-882f6a2bc4ee"), // Sound/Mixers/AreaType_Mixer
        ]),
        // sound/mixers/ambienttype_mixer
        ("da912499-0212-4521-937c-14b17e3855b3", "fbfaca67-d145-40e7-b2e1-07b9c9660e96",
        [
            ("760ced80-96a6-4406-beaf-0dfa2f7d2700", "52901639-9e99-4d9d-ba20-c46179c06427"), // 1101904452
            ("fb638781-f876-44fb-ba3e-bcd754b28d2d", "ce83a6b7-a9d6-4898-bca8-a3c4455016cd"), // 1129565207
            ("0ad13aa2-b7f3-4972-bf77-b0e4fba1ecd3", "f717fd03-ed95-4c4d-a2e0-0c8e9e07d16d"), // 1334391158
            ("be632c65-8461-4ca1-9480-b16ca6342bdf", "12e1692b-4f04-41a2-94da-dd2415dae232"), // 1579081631
            ("a19a09a1-9786-439d-a585-060277ffa386", "3b027364-85f9-430c-a959-e9b0d6a539d1"), // 1602236035
            ("5352c57a-d8f4-4588-a1cd-3fd9e45f4446", "89c30252-d5e8-4130-9490-5318aa3d0f8f"), // 1943623247
            ("fca2d11d-206a-4594-aaed-4c0e1905f086", "3ab77b54-092c-4438-83c2-46261146ab61"), // 2520721738
            ("c62ca8f5-4172-463e-b554-47973324d1a5", "14af200d-bb40-4cb8-ac9e-0afb29391126"), // 4009676090
            ("f5200958-abcf-4d63-86df-0f1865b703cb", "e466e466-b70f-436f-9b38-aca531994deb"), // 4093128155
            ("c481bd51-6f0e-4baf-8aab-b4c6fd9000b1", "63be4d2a-6830-45ee-be47-4c5d662e508c"), // Sound/Mixers/AmbientType_Mixer
        ]),
        // sound/streampools/gamesound
        ("94647960-d9c8-4364-b0e4-1d37135b79fc", "919f0638-adea-49c8-8229-6f603c84b68f",
        [
            ("734860dc-bf6e-4d7d-8df0-701ef5fe7205", "6844d874-8ed3-421e-a231-652c41ca220d"), // Sound/StreamPools/GameSound
        ]),
    ];
}
