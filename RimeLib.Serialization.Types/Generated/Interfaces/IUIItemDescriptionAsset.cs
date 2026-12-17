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

/// <summary>UIItemDescriptionAsset, in Havana, Venice, Warsaw.</summary>
public interface IUIItemDescriptionAsset : IAsset
{
	RefArray<IUIItemDescriptionAsset> Children { get; set; }
	RefArray<IUIItemDescription> Items { get; set; }
}
