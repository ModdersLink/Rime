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

/// <summary>TabletCommanderJoinServerMessage, in Warsaw.</summary>
public interface ITabletCommanderJoinServerMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string ServerName { get; set; }
	/// <summary>In Warsaw.</summary>
	string ServerVersion { get; set; }
}
