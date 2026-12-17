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

/// <summary>FreeStreamingChunksLoadInfo, in Havana, Warsaw.</summary>
public interface IFreeStreamingChunksLoadInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool IsLocalized { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsOptional { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NumPartitions { get; set; }
}
