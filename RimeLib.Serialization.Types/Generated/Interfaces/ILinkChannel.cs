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

/// <summary>LinkChannel, in Havana, Warsaw.</summary>
public interface ILinkChannel : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int Id { get; set; }
	/// <summary>In Havana.</summary>
	int LinkTypeHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
