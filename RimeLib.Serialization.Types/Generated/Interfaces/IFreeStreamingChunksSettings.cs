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

/// <summary>FreeStreamingChunksSettings, in Havana, Warsaw.</summary>
public interface IFreeStreamingChunksSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IFreeStreamingChunksLoadInfo> ChunkSuperBundles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> SuperBundles { get; set; }
}
