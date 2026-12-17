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

/// <summary>SimpleDofParamConverterEntityData, in Warsaw.</summary>
public interface ISimpleDofParamConverterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	float BlurFilterDeviation { get; set; }
	/// <summary>In Warsaw.</summary>
	float FarDistanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float FocusDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float NearDistanceScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float Scale { get; set; }
}
