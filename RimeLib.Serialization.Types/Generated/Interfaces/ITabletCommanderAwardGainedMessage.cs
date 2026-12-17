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

/// <summary>TabletCommanderAwardGainedMessage, in Warsaw.</summary>
public interface ITabletCommanderAwardGainedMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ITabletCommanderAwardData Award { get; set; }
}
