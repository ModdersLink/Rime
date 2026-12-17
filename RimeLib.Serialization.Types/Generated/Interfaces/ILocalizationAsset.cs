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

/// <summary>LocalizationAsset, in Havana, Venice, Warsaw.</summary>
public interface ILocalizationAsset : IAsset
{
	RefArray<IUITextDatabase> LocalizedTexts { get; set; }
}
