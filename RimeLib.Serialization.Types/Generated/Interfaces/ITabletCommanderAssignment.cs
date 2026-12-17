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

/// <summary>TabletCommanderAssignment, in Warsaw.</summary>
public interface ITabletCommanderAssignment : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ITabletCommanderAwardData AssignmentAwardData { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderAwardCriteria> Criterias { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderAwardData> Dependencies { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderDogTagData> DogTags { get; set; }
}
