using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// The ids Frostbite 2013.2's build gives the connections of what it puts into a static model group: from the lowest bit
/// two bits of slot, eleven of the member's place from 1, eleven of the instance and eight of the component, all set for
/// the object itself. An event's slot is the health state it is of, 0 being the last. A property's slot 0 on the object
/// itself is whether it is there at all.
/// </summary>
/// <remarks>
/// Read off Battlefield 4's MP_Prison: each light its groups' lamps, generators and chairs are connected to is where the
/// group's physics places the instance (0.00 m, the next one of the member 2 m away or more), and the two parts of its
/// bunk beds are connected to each other as their blueprint connects components 0 and 1, by OnHealthState1 and 2. MP_Siege's
/// sliding doors give their frames, which a group has, the Enabled they give their wings.
/// </remarks>
public class GroupMembers : IGroupMembers
{
    private const int c_SlotBits = 2;
    private const int c_MemberBits = 11;
    private const int c_InstanceBits = 11;
    private const int c_NoComponent = 0xFF;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public GroupMember? Of(int p_Id)
    {
        var s_Slot = p_Id & ((1 << c_SlotBits) - 1);
        var s_Member = (p_Id >> c_SlotBits) & ((1 << c_MemberBits) - 1);
        var s_Instance = (p_Id >> (c_SlotBits + c_MemberBits)) & ((1 << c_InstanceBits) - 1);
        var s_Component = (int)((uint)p_Id >> (c_SlotBits + c_MemberBits + c_InstanceBits));
        return s_Member == 0
            ? null
            : new GroupMember(s_Member - 1, s_Instance, s_Component == c_NoComponent ? null : s_Component,
                (int)Frostbite.Utils.HashQuick(s_Slot == 0 ? "OnDestroyed" : $"OnHealthState{s_Slot}"),
                s_Slot == 0 && s_Component == c_NoComponent ? (int)Frostbite.Utils.HashQuick("Enabled") : null);
    }
}
