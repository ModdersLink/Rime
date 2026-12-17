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

/// <summary>HubMatchData, in Havana.</summary>
public interface IHubMatchData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string LevelName { get; set; }
	/// <summary>In Havana.</summary>
	string StartPoint { get; set; }
}
