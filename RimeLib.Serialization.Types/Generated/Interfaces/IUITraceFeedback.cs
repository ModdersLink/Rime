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

/// <summary>UITraceFeedback, in Havana.</summary>
public interface IUITraceFeedback : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint LineCount { get; set; }
	/// <summary>In Havana.</summary>
	float LineTime { get; set; }
	/// <summary>In Havana.</summary>
	List<IUITraceLineParams> LineVarieties { get; set; }
}
