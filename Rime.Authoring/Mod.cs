using System.Text.Json;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace Rime.Authoring;

internal static class Mod
{
    internal static void Write(string p_Path, string p_Name, DatabasePartition p_Model)
    {
        var s_Manifest = new
        {
            Name = p_Model.Name,
            Version = "1.0.0",
            HasVeniceEXT = true,
            Superbundles = new[] { "Win32/" + p_Name }
        };
        File.WriteAllText(Path.Combine(p_Path, "mod.json"), JsonSerializer.Serialize(s_Manifest));
        var s_Shared = Directory.CreateDirectory(Path.Combine(p_Path, "ext", "Shared"));
        File.WriteAllText(Path.Combine(s_Shared.FullName, "__init__.lua"), $$"""
            if not SharedUtils:IsClientModule() then return end

            local level = 'levels/mp_subway/mp_subway'
            local mounted = false
            Events:Subscribe('Level:LoadResources', function(name)
                if name:lower() == level and not mounted then
                    ResourceManager:MountSuperBundle('{{p_Name}}')
                    mounted = true
                end
            end)

            Hooks:Install('ResourceManager:LoadBundles', 100, function(hook, bundles, compartment)
                if mounted and bundles[1] and bundles[1]:lower() == level then
                    table.insert(bundles, '{{p_Name}}')
                end
                hook:Pass(bundles, compartment)
            end)
            """);

        var s_Client = Directory.CreateDirectory(Path.Combine(p_Path, "ext", "Client"));
        File.WriteAllText(Path.Combine(s_Client.FullName, "__init__.lua"), $$"""
            local attempted = false
            local bus
            Events:Subscribe('Level:Destroy', function()
                attempted = false
                bus = nil
            end)

            Events:Subscribe('Client:UpdateInput', function()
                if attempted then return end
                local player = PlayerManager:GetLocalPlayer()
                if not player or not player.soldier then return end
                attempted = true
                if (SharedUtils:GetLevelName() or ''):lower() ~= 'levels/mp_subway/mp_subway' then return end

                local blueprint = ResourceManager:FindInstanceByGuid(
                    Guid('{{p_Model.PartitionGuid}}'), Guid('{{p_Model.PrimaryInstanceGuid}}'))
                if not blueprint then
                    print('Rime could not find the model blueprint')
                    return
                end

                local origin = player.soldier.worldTransform
                local transform = LinearTransform()
                transform.trans = origin.trans - origin.forward * 3.0
                bus = EntityManager:CreateEntitiesFromBlueprint(blueprint, transform)
                if not bus then
                    print('Rime could not create the model')
                    return
                end
                for _, entity in pairs(bus.entities) do
                    entity:Init(Realm.Realm_Client, true)
                end
            end)
            """);
    }
}
