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

/// <summary>InputActionsData, in Havana, Venice, Warsaw.</summary>
public interface IInputActionsData : IDataContainer
{
	InputConceptIdentifiers ConceptIdentifier { get; set; }
	InputConceptIdentifiers CopyKeyBindingFrom { get; set; }
	bool HideInKeyBindings { get; set; }
	RefArray<IInputActionData> InputActions { get; set; }
	string NameSid { get; set; }
}
