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

/// <summary>IndirectCubeMapData, in Havana, Warsaw.</summary>
public interface IIndirectCubeMapData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Resolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Scale { get; set; }
}
