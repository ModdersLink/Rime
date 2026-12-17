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

/// <summary>ActionDescription, in Havana.</summary>
public interface IActionDescription : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CommanderActionType Action { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> ContextSpecificText { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementText DefaultText { get; set; }
}
