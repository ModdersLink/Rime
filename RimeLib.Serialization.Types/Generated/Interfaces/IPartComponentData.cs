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

/// <summary>PartComponentData, in Havana, Venice, Warsaw.</summary>
public interface IPartComponentData : IComponentData
{
	bool AnimatePhysics { get; set; }
	RefArray<IHealthStateData> HealthStates { get; set; }
	bool IsFragile { get; set; }
	bool IsNetworkable { get; set; }
	bool IsSupported { get; set; }
	bool IsWindow { get; set; }
	RefArray<IPartLinkData> PartLinks { get; set; }
}
