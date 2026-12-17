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

/// <summary>VisionBoxSettings, in Venice.</summary>
public interface IVisionBoxSettings : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float DecreaseXz { get; set; }
	/// <summary>In Venice.</summary>
	float LowerTop { get; set; }
	/// <summary>In Venice.</summary>
	float RaiseBottom { get; set; }
	/// <summary>In Venice.</summary>
	float RaiseBottomHuman { get; set; }
}
