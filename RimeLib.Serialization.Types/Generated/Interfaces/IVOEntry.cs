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

/// <summary>VOEntry, in Havana.</summary>
public interface IVOEntry : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint Id { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> VO { get; set; }
}
