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

/// <summary>NetPerfGraphProperties, in Havana.</summary>
public interface INetPerfGraphProperties : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IUIElementColor GraphBorderColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor GraphGridColor { get; set; }
	/// <summary>In Havana.</summary>
	float GraphMargin { get; set; }
	/// <summary>In Havana.</summary>
	uint GraphNumHeightDividers { get; set; }
	/// <summary>In Havana.</summary>
	float GraphVertLineIntervals { get; set; }
}
