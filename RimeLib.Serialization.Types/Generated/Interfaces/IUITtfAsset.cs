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

/// <summary>UITtfAsset, in Warsaw.</summary>
public interface IUITtfAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	string FontFamilyName { get; set; }
	/// <summary>In Warsaw.</summary>
	ResourceRef FontResource { get; set; }
}
