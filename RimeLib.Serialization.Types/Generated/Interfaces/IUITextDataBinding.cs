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

/// <summary>UITextDataBinding, in Havana, Venice, Warsaw.</summary>
public interface IUITextDataBinding : IUIDataBinding
{
	bool OverrideDirectAccess { get; set; }
	bool Refresh { get; set; }
	string StaticText { get; set; }
	IUIDataSourceInfo TextData { get; set; }
	IUIDataSourceInfo Visibility { get; set; }
}
