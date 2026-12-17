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

/// <summary>UICustomizationDisplay, in Havana, Warsaw.</summary>
public interface IUICustomizationDisplay : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUICustomizationCategoryOrdering> CategoryOrdering { get; set; }
}
