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

/// <summary>UIBattlepackItemDescription, in Havana, Warsaw.</summary>
public interface IUIBattlepackItemDescription : IUIItemDescription
{
	/// <summary>In Havana, Warsaw.</summary>
	string Category { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TexturePath { get; set; }
}
