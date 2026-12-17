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

/// <summary>UIFontCollection, in Venice.</summary>
public interface IUIFontCollection : IAsset
{
	/// <summary>In Venice.</summary>
	ResourceBundleKind BundleKind { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUIFontAsset> Fonts { get; set; }
	/// <summary>In Venice.</summary>
	LanguageFormat Language { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUITextDatabase> TextDatabase { get; set; }
}
