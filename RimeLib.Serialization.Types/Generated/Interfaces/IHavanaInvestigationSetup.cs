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

/// <summary>HavanaInvestigationSetup, in Havana.</summary>
public interface IHavanaInvestigationSetup : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> ClueTypes { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> EvidenceCases { get; set; }
	/// <summary>In Havana.</summary>
	List<IVOEntry> VOTable { get; set; }
}
