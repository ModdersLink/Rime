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

/// <summary>UIOptionKeyBindingsType, in Havana, Warsaw.</summary>
public interface IUIOptionKeyBindingsType : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string ActivatorEventName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIInputConceptFilterData> Filters { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ID { get; set; }
}
