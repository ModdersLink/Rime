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

/// <summary>ViewFxData, in Venice, Warsaw.</summary>
public interface IViewFxData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float BlurAdd { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IColorTintData ColorTint { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ColorTintEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IPoissonRadialBlurData PoissonRadialBlur { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PoissonRadialBlurEnable { get; set; }
}
