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

/// <summary>UIOnDemandFontComponentData, in Havana, Venice, Warsaw.</summary>
public interface IUIOnDemandFontComponentData : IUIComponentData
{
	/// <summary>In Venice.</summary>
	RefArray<IUIFontCollection> FontCollections { get; set; }
}
