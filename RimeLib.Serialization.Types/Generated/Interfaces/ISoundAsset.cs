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

/// <summary>SoundAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<ISoundDataReference> ReferencedData { get; set; }
	CtrRef<ISoundScopeData> Scope { get; set; }
}
