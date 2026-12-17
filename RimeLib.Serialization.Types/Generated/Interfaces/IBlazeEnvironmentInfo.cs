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

/// <summary>BlazeEnvironmentInfo, in Havana.</summary>
public interface IBlazeEnvironmentInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string Label { get; set; }
	/// <summary>In Havana.</summary>
	string ServiceValue { get; set; }
}
