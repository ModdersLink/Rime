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

/// <summary>UIColorTemplate, in Venice.</summary>
public interface IUIColorTemplate : IAsset
{
	/// <summary>In Venice.</summary>
	bool Active { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUIColor> Colors { get; set; }
}
