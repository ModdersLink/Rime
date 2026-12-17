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

/// <summary>IntentData, in Venice.</summary>
public interface IIntentData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float DefaultModifier { get; set; }
	/// <summary>In Venice.</summary>
	string Name { get; set; }
}
