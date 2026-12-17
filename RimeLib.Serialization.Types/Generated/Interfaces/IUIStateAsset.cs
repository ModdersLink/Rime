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

/// <summary>UIStateAsset, in Havana, Venice, Warsaw.</summary>
public interface IUIStateAsset : IAsset
{
	/// <summary>In Venice.</summary>
	RefArray<IUIAsset> ActionscriptLibraries { get; set; }
	List<string> ActionscriptNames { get; set; }
	string StateName { get; set; }
	string StatePath { get; set; }
	RefArray<IUIComponentData> UIComponents { get; set; }
}
