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

/// <summary>CurveData, in Havana, Warsaw.</summary>
public interface ICurveData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CurveType CurveType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> InTanX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> InTanY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsStatic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsWeighted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> OutTanX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> OutTanY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	InfinityType PostInfinity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	InfinityType PreInfinity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> X { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> Y { get; set; }
}
