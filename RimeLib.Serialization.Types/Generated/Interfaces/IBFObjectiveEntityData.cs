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

/// <summary>BFObjectiveEntityData, in Havana, Warsaw.</summary>
public interface IBFObjectiveEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	string DescriptionSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DontShowBigWidget { get; set; }
	/// <summary>In Havana.</summary>
	string FailedSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	int IndentLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ObjectiveCount { get; set; }
	/// <summary>In Havana.</summary>
	bool Optional { get; set; }
	/// <summary>In Havana.</summary>
	bool RemoveOnSuccess { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ShortSid { get; set; }
	/// <summary>In Havana.</summary>
	int SortPriority { get; set; }
}
