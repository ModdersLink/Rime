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

/// <summary>SoundDataAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundDataAsset : IAsset
{
	List<ISoundDataChunk> Chunks { get; set; }
	/// <summary>In Venice.</summary>
	uint NameHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoundDataPolicy> Policy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte PrimePriority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte RequestPriority { get; set; }
}
