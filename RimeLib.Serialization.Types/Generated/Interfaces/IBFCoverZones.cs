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

/// <summary>BFCoverZones, in Havana, Warsaw.</summary>
public interface IBFCoverZones : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFCoverZoneDefinition> CoverZonesOpen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFCoverZoneDefinition> CoverZonesOpenDirectional { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFCoverZoneDefinition> CoverZonesOut { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFCoverZoneDefinition> CoverZonesOver { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFCoverZoneDefinition> CoverZonesOverAndOut { get; set; }
}
