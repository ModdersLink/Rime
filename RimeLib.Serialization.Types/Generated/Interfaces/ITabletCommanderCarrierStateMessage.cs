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

/// <summary>TabletCommanderCarrierStateMessage, in Warsaw.</summary>
public interface ITabletCommanderCarrierStateMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte Team1CarrierHealth { get; set; }
	/// <summary>In Warsaw.</summary>
	byte Team1CarrierState { get; set; }
	/// <summary>In Warsaw.</summary>
	byte Team2CarrierHealth { get; set; }
	/// <summary>In Warsaw.</summary>
	byte Team2CarrierState { get; set; }
}
