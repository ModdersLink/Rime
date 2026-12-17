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

/// <summary>TabletCommanderConnectionDeniedMessage, in Warsaw.</summary>
public interface ITabletCommanderConnectionDeniedMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	TabletCommanderConnectionDeniedReason DeniedReason { get; set; }
	/// <summary>In Warsaw.</summary>
	uint TCServerProtocolVersion { get; set; }
}
