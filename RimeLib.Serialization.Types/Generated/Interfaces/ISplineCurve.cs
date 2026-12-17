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

/// <summary>SplineCurve, in Havana, Warsaw.</summary>
public interface ISplineCurve : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 GValues0 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 GValues1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 GValues2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 GValues3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 GValues4 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 GValues5 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SplineType SplineType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 XValues0 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 XValues1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 XValues2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 YValues0 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 YValues1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 YValues2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 YValues3 { get; set; }
}
