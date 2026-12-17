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

/// <summary>SoldierZiplineComponentData, in Havana.</summary>
public interface ISoldierZiplineComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	IAimingConstraintsData AimingConstraints { get; set; }
	/// <summary>In Havana.</summary>
	CharacterPoseType AutoAttachPoseType { get; set; }
	/// <summary>In Havana.</summary>
	IZiplineBinding Binding { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TrolleyMesh { get; set; }
}
