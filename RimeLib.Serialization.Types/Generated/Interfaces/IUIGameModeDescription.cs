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

/// <summary>UIGameModeDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIGameModeDescription : IUIItemDescription
{
	string Abbreviation { get; set; }
	int BattlelogId { get; set; }
	string Desc { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ExcludeFromBrowser { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Hint { get; set; }
	string Identifier { get; set; }
	string Name { get; set; }
	string TexturePath { get; set; }
	List<IGameModeVariation> Variations { get; set; }
}
