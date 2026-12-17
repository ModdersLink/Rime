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

/// <summary>HavanaCase, in Havana.</summary>
public interface IHavanaCase : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Clues { get; set; }
	/// <summary>In Havana.</summary>
	string Code { get; set; }
	/// <summary>In Havana.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	int EpisodeStart { get; set; }
	/// <summary>In Havana.</summary>
	string RewardTextClosed { get; set; }
	/// <summary>In Havana.</summary>
	string RewardTextOpen { get; set; }
	/// <summary>In Havana.</summary>
	string RewardTextureId { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatsCategory { get; set; }
	/// <summary>In Havana.</summary>
	string Summary { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana.</summary>
	string Title { get; set; }
}
