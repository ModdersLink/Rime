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

/// <summary>UICreditsAsset, in Havana, Venice, Warsaw.</summary>
public interface IUICreditsAsset : IAsset
{
	/// <summary>In Venice.</summary>
	List<IUICreditsPage> Pages { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUICreditsRow> Rows { get; set; }
}
