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

/// <summary>OrderSettings, in Venice.</summary>
public interface IOrderSettings : IAsset
{
	/// <summary>In Venice.</summary>
	RefArray<IOrderReadiness> Orders { get; set; }
}
