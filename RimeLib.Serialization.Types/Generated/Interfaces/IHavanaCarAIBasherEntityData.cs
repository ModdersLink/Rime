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

/// <summary>HavanaCarAIBasherEntityData, in Havana.</summary>
public interface IHavanaCarAIBasherEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float InitialSpeed { get; set; }
	/// <summary>In Havana.</summary>
	BasherStopType StopType { get; set; }
	/// <summary>In Havana.</summary>
	bool UseInitialSpeed { get; set; }
}
