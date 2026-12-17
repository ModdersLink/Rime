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

/// <summary>UIElementText, in Havana, Warsaw.</summary>
public interface IUIElementText : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIElementTextEntry> Entries { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment HorizonalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Multiline { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Sid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment VerticalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Wordwrap { get; set; }
}
