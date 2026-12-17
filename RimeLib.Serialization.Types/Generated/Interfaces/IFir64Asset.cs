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

/// <summary>Fir64Asset, in Havana.</summary>
public interface IFir64Asset : IAsset
{
	/// <summary>In Havana.</summary>
	List<float> Coefficients { get; set; }
}
