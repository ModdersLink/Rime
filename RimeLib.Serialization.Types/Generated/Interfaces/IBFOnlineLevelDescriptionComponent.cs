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

/// <summary>BFOnlineLevelDescriptionComponent, in Havana, Warsaw.</summary>
public interface IBFOnlineLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceLocalServerBackend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForcePersistenceGameType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	PersistenceGameType ForcedPersistenceGameType { get; set; }
}
