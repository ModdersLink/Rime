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

/// <summary>EnlightenInputInstance, in Venice.</summary>
public interface IEnlightenInputInstance : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	string Asset { get; set; }
	/// <summary>In Venice.</summary>
	string ObjectVariation { get; set; }
	/// <summary>In Venice.</summary>
	int SystemId { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
