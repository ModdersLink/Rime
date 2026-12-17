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

/// <summary>BoostData, in Havana, Warsaw.</summary>
public interface IBoostData : IAsset
{
	/// <summary>In Warsaw, Havana.</summary>
	uint Identifier { get; set; }
	/// <summary>In Havana.</summary>
	string ItemKey { get; set; }
	/// <summary>In Warsaw.</summary>
	string Key { get; set; }
	/// <summary>In Havana.</summary>
	float ReputationModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScoreModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IScoringBucketModifierData> ScoringBucketModifiers { get; set; }
	/// <summary>In Havana.</summary>
	int SellPrice { get; set; }
	/// <summary>In Havana.</summary>
	float StatEventModifier { get; set; }
	/// <summary>In Havana.</summary>
	List<int> StatEvents { get; set; }
	/// <summary>In Havana.</summary>
	int TimePeriod { get; set; }
	/// <summary>In Havana.</summary>
	List<IBoostKitData> kitData { get; set; }
}
