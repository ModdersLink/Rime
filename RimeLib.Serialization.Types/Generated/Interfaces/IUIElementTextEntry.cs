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

/// <summary>UIElementTextEntry, in Havana, Warsaw.</summary>
public interface IUIElementTextEntry : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIDataSource DataSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string FloatFormat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Text { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UITextEntryType TextType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseLocalization { get; set; }
}
