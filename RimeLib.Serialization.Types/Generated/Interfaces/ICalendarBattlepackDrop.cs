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

/// <summary>CalendarBattlepackDrop, in Havana, Warsaw.</summary>
public interface ICalendarBattlepackDrop : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	int BattlepackNumber { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IBattlepackData> Battlepacks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ReleaseDateTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RequiredLicense { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ValidDays { get; set; }
}
