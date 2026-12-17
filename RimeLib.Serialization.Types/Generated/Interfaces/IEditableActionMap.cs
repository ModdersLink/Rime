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

/// <summary>EditableActionMap, in Havana, Venice, Warsaw.</summary>
public interface IEditableActionMap : IEbxSerializable
{
	CtrRef<IEntryInputActionMapsData> ActionMap { get; set; }
	IEditableActions ConfigurationLayout { get; set; }
	string Id { get; set; }
	string NameId { get; set; }
}
