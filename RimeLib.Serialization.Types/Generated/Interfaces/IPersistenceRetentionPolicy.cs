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

/// <summary>PersistenceRetentionPolicy, in Havana, Venice, Warsaw.</summary>
public interface IPersistenceRetentionPolicy : IAsset
{
	int DailyHistoryCount { get; set; }
	int MonthlyHistoryCount { get; set; }
	int WeeklyHistoryCount { get; set; }
}
