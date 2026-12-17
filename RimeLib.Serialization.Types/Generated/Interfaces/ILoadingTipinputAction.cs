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

/// <summary>LoadingTipinputAction, in Havana.</summary>
public interface ILoadingTipinputAction : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	UIInputAction InputAction { get; set; }
	/// <summary>In Havana.</summary>
	int TipToApplyTo { get; set; }
}
