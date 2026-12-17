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

/// <summary>SpartaDataAsset, in Warsaw.</summary>
public interface ISpartaDataAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	GUID ChunkGuid { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ChunkSize { get; set; }
	/// <summary>In Warsaw.</summary>
	string LocalPath { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IOffsetInfo> Offsets { get; set; }
}
