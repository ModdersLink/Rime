///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>SoldierEmoteComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierEmoteComponentData : IComponentData
{
	ISoldierEmoteBinding Binding { get; set; }
	RefArray<ISoldierEmoteNetworkedMessageMapping> NetworkedMessageMappings { get; set; }
}
