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

/// <summary>GeographicalLevelDescriptionComponent, in Venice, Warsaw.</summary>
public interface IGeographicalLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IGeographicalData> GeographicalData { get; set; }
}
