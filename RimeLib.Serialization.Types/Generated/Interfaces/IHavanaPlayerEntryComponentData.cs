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

/// <summary>HavanaPlayerEntryComponentData, in Havana.</summary>
public interface IHavanaPlayerEntryComponentData : IPlayerEntryComponentData, IGameComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AIExitVehicleAnimationType { get; set; }
	/// <summary>In Havana.</summary>
	bool FirstPersonDefaultCameraViews { get; set; }
}
