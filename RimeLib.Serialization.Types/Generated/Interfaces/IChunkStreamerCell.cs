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

/// <summary>ChunkStreamerCell, in Venice.</summary>
public interface IChunkStreamerCell : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	string BundleName { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec2> Shape { get; set; }
}
