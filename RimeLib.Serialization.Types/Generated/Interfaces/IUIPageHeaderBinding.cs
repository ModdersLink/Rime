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

/// <summary>UIPageHeaderBinding, in Havana, Venice, Warsaw.</summary>
public interface IUIPageHeaderBinding : IUIDataBinding
{
	IUIDataSourceInfo Header { get; set; }
	IUIDataSourceInfo Icon { get; set; }
	List<IUILevelSpecificPageHeader> LevelSpecificHeaders { get; set; }
	string StaticHeader { get; set; }
	string StaticIcon { get; set; }
	string StaticSubHeader { get; set; }
	IUIDataSourceInfo SubHeader { get; set; }
}
