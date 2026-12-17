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

/// <summary>BFAISoundDefaults, in Havana.</summary>
public interface IBFAISoundDefaults : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IBFAISound> Sounds { get; set; }
}
