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

/// <summary>BFUIColorizationData, in Havana, Warsaw.</summary>
public interface IBFUIColorizationData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	BFUIColorizationMode ColorizationMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIIconState IconState { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIIconState SpectatorIconState { get; set; }
}
