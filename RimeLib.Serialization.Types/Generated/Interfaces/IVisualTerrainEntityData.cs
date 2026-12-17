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

/// <summary>VisualTerrainEntityData, in Venice, Warsaw.</summary>
public interface IVisualTerrainEntityData : IEntityData
{
	/// <summary>In Warsaw.</summary>
	ResourceRef DecalsResource { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IVisualTerrainSettings> Settings { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITerrainData> Terrain { get; set; }
}
