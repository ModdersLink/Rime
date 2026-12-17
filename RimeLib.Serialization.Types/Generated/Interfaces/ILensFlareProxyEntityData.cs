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

/// <summary>LensFlareProxyEntityData, in Havana.</summary>
public interface ILensFlareProxyEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float AlphaScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LensFlare { get; set; }
	/// <summary>In Havana.</summary>
	float SizeScale { get; set; }
}
