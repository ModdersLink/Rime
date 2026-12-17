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

/// <summary>ProfileOptionDataEnumItem, in Havana, Venice, Warsaw.</summary>
public interface IProfileOptionDataEnumItem : IEbxSerializable
{
	bool Default { get; set; }
	string DisplayName { get; set; }
	/// <summary>In Havana.</summary>
	List<int> Enabled { get; set; }
}
