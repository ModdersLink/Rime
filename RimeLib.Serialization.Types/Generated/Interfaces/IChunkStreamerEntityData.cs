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

/// <summary>ChunkStreamerEntityData, in Venice.</summary>
public interface IChunkStreamerEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	List<IChunkStreamerCell> Cells { get; set; }
}
