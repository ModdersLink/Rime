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

/// <summary>SoundPatchConfigurationAssetEntry, in Venice.</summary>
public interface ISoundPatchConfigurationAssetEntry : ISoundPatchConfigurationEntry
{
	/// <summary>In Venice.</summary>
	uint NameHash { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAsset> Value { get; set; }
}
