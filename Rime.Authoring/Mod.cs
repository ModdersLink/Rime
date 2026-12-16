using System.Text.Json;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace Rime.Authoring;

internal static class Mod
{
    internal static void Write(string p_Path, string p_Name, DatabasePartition p_Model,
        float[]? p_Placement, Condition[] p_Conditions)
    {
        var s_Manifest = new
        {
            Name = p_Model.Name,
            Version = "1.0.0",
            HasVeniceEXT = true,
            Superbundles = new[] { "Win32/" + p_Name }
        };
        File.WriteAllText(Path.Combine(p_Path, "mod.json"), JsonSerializer.Serialize(s_Manifest));
        var s_Position = p_Placement is [var x, var y, var z]
            ? FormattableString.Invariant($"Vec3({x:R}, {y:R}, {z:R})") : "nil";
        var s_Shared = Directory.CreateDirectory(Path.Combine(p_Path, "ext", "Shared"));
        var s_Rules = JsonSerializer.Serialize(p_Conditions, JsonSerializerOptions.Web)
            .Replace("]=", @"]\u003d");
        File.WriteAllText(Path.Combine(s_Shared.FullName, "__init__.lua"), $$"""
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

            local server = SharedUtils:IsServerModule()
            local ready = false
            local position
            local bus
            local event = '{{p_Name}}:Position'

            if server then
                NetEvents:Subscribe(event, function(player)
                    if position then NetEvents:SendToLocal(event, player, position) end
                end)
            else
                NetEvents:Subscribe(event, function(value)
                    position = value
                end)
            end

            Events:Subscribe('Level:Loaded', function()
                ready = mounted
                position = {{s_Position}}
                if ready and not server and not position then NetEvents:SendLocal(event) end
            end)

            Events:Subscribe('Level:Destroy', function()
                mounted = false
                ready = false
                position = nil
                bus = nil
            end)

            Events:Subscribe('Engine:Update', function()
                if not ready then return end
                if server and not position then
                    for _, player in pairs(PlayerManager:GetPlayers()) do
                        if player.soldier then
                            local origin = player.soldier.worldTransform
                            position = origin.trans - origin.forward * 3.0
                            NetEvents:BroadcastLocal(event, position)
                            break
                        end
                    end
                end
                if not position then return end
                ready = false
                local blueprint = ResourceManager:FindInstanceByGuid(
                    Guid('{{p_Model.PartitionGuid}}'), Guid('{{p_Model.PrimaryInstanceGuid}}'))
                if not blueprint then
                    print('Rime could not find the model blueprint')
                    return
                end
                local transform = LinearTransform()
                transform.trans = position
                bus = EntityManager:CreateEntitiesFromBlueprint(blueprint, transform)
                if not bus then
                    print('Rime could not create the model')
                    return
                end
                for _, entity in pairs(bus.entities) do
                    entity:Init(server and Realm.Realm_Server or Realm.Realm_Client, true)
                end
            end)

            if server then return end
            local rules = json.decode([=[{{s_Rules}}]=])
            Events:Subscribe('{{p_Name}}:Input', function(name, value)
                if not bus then return end
                for _, rule in ipairs(rules) do
                    if rule.input == name then
                        local active = rule.op == '>' and value > rule.value or rule.op == '<' and value < rule.value
                        for _, entity in pairs(bus.entities) do
                            EntityManager:SetAnimationBool(entity, rule.index, active)
                        end
                    end
                end
            end)
            """);
    }
}
