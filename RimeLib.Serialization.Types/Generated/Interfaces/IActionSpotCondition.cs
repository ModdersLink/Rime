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

/// <summary>ActionSpotCondition, in Havana.</summary>
public interface IActionSpotCondition : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<int> Conditions { get; set; }
}
