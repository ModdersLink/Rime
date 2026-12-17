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

/// <summary>UIOptionsConsoleControlsTextFieldMappings, in Havana, Warsaw.</summary>
public interface IUIOptionsConsoleControlsTextFieldMappings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUIOptionControlTextFieldMapping_BothChanging> BothChanging { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUIOptionControlTextFieldMapping_NonChanging> NonChanging { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUIOptionControlTextFieldMapping_UnaryChanging> UnaryChanging { get; set; }
}
