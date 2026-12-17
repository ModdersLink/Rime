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

/// <summary>SoundEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISoundEntityData : IEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableOnCreation { get; set; }
	/// <summary>In Venice.</summary>
	int ObstructionHandle { get; set; }
	bool PlayOnCreation { get; set; }
	CtrRef<ISoundAsset> Sound { get; set; }
	LinearTransform Transform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseParentTransform { get; set; }
}
