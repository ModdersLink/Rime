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

/// <summary>MaterialSoldierSoundSettings, in Venice, Warsaw.</summary>
public interface IMaterialSoldierSoundSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundAsset> FootStepSound { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundAsset> LandSound { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundAsset> ProneSound { get; set; }
}
