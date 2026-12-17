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

/// <summary>PropertyChannel, in Havana, Warsaw.</summary>
public interface IPropertyChannel : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	int FieldTypeHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Id { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
