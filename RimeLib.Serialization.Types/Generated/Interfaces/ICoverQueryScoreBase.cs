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

/// <summary>CoverQueryScoreBase, in Havana, Warsaw.</summary>
public interface ICoverQueryScoreBase : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CoverQueryCurveXSource CurveXSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ICoverQueryFilter Filter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CoverQueryPosition FromPosition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CoverQueryDirection ReferenceDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> Score { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CoverQueryPosition ToPosition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> X { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CoverQueryStyle XStyle { get; set; }
}
