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

/// <summary>StreamGridEntityData, in Venice.</summary>
public interface IStreamGridEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	float CellSize { get; set; }
	/// <summary>In Venice.</summary>
	List<IStreamGridCell> Cells { get; set; }
	/// <summary>In Venice.</summary>
	int MaxStreamInCountPerFrame { get; set; }
	/// <summary>In Venice.</summary>
	int MaxStreamOutCountPerFrame { get; set; }
	/// <summary>In Venice.</summary>
	float ViewDistance { get; set; }
}
