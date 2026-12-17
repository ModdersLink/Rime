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

/// <summary>EventScaleData, in Venice, Warsaw.</summary>
public interface IEventScaleData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	StatEvent Event { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Scale { get; set; }
}
