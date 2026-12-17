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

/// <summary>UIButtonDataBinding, in Havana, Venice, Warsaw.</summary>
public interface IUIButtonDataBinding : IUIDataBinding
{
	IUIDataSourceInfo ButtonsDatasource { get; set; }
	IUIButtonSet DefaultButtonSet { get; set; }
	bool InputOnRelease { get; set; }
	bool InvertVisible { get; set; }
	IUIDataSourceInfo Visibility { get; set; }
	bool Visible { get; set; }
}
