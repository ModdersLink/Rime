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

/// <summary>MixGroupPropertyParameters, in Havana, Warsaw.</summary>
public interface IMixGroupPropertyParameters : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float DefaultValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableOffsetMinMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverrideDefaultValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Property { get; set; }
}
