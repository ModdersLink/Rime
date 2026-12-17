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

/// <summary>MixGroup, in Havana, Venice, Warsaw.</summary>
public interface IMixGroup : IDataContainer
{
	ushort GroupIndex { get; set; }
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	uint NameHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMixGroupPropertyParameters> Parameters { get; set; }
	ushort ParentGroupIndex { get; set; }
}
