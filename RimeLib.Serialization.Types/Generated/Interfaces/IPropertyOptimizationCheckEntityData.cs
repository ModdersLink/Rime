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

/// <summary>PropertyOptimizationCheckEntityData, in Warsaw.</summary>
public interface IPropertyOptimizationCheckEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	float Epsilon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	bool InBool_1 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool InBool_2 { get; set; }
	/// <summary>In Warsaw.</summary>
	float InFloat_1 { get; set; }
	/// <summary>In Warsaw.</summary>
	float InFloat_2 { get; set; }
	/// <summary>In Warsaw.</summary>
	int InInt_1 { get; set; }
	/// <summary>In Warsaw.</summary>
	int InInt_2 { get; set; }
}
