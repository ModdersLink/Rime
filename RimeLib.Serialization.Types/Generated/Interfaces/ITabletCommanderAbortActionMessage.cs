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

/// <summary>TabletCommanderAbortActionMessage, in Warsaw.</summary>
public interface ITabletCommanderAbortActionMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte ActionType { get; set; }
}
