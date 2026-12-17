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

/// <summary>ChainlinkManagerEntityData, in Warsaw.</summary>
public interface IChainlinkManagerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	uint BaseTickets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float LinkScoreMulitplier { get; set; }
	/// <summary>In Warsaw.</summary>
	float NotificationRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId TeamId { get; set; }
}
