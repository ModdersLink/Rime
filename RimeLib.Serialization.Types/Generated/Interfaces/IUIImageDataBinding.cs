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

/// <summary>UIImageDataBinding, in Havana, Venice, Warsaw.</summary>
public interface IUIImageDataBinding : IUIDataBinding
{
	/// <summary>In Havana, Warsaw.</summary>
	UIAlignMode AlignMode { get; set; }
	IUIDataSourceInfo ImageData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIScaleMode ScaleMode { get; set; }
	string StaticImageUrl { get; set; }
	IUIDataSourceInfo Visibility { get; set; }
	bool Visible { get; set; }
}
