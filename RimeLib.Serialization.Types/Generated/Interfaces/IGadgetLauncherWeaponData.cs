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

/// <summary>GadgetLauncherWeaponData, in Havana.</summary>
public interface IGadgetLauncherWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> InvalidLaunchCrosshairType { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LaunchController { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> MeshPreview { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ValidLaunchCrosshairType { get; set; }
}
