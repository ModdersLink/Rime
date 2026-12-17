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

/// <summary>UICreditsRow, in Havana, Warsaw.</summary>
public interface IUICreditsRow : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUICreditsColumn> Columns { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UICreditsTextType TextType { get; set; }
}
