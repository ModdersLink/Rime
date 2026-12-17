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

/// <summary>QualityScalableBool, in Havana, Warsaw.</summary>
public interface IQualityScalableBool : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool High { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Low { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Medium { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Ultra { get; set; }
}
