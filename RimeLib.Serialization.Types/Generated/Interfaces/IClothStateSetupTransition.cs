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

/// <summary>ClothStateSetupTransition, in Warsaw.</summary>
public interface IClothStateSetupTransition : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint TransitionLodIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	uint TransitionLodStateIndex { get; set; }
}
