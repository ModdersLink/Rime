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

/// <summary>UIImmediateModeFontBundle, in Warsaw.</summary>
public interface IUIImmediateModeFontBundle : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string BundlePath { get; set; }
	/// <summary>In Warsaw.</summary>
	LanguageFormat Language { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IUITtfAsset> TtfAssets { get; set; }
}
