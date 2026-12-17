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

/// <summary>SensingManagerEntityData, in Venice.</summary>
public interface ISensingManagerEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	List<ISensingSphere> SenseTerrainAreas { get; set; }
}
