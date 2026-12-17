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

/// <summary>PersistenceData, in Havana, Venice, Warsaw.</summary>
public interface IPersistenceData : IAbstractPersistenceData
{
	CtrRef<IPersistenceStatGroup> ClientDefaultGroup { get; set; }
	string ClubPersistenceName { get; set; }
	List<IPersistenceConsumableMapping> ConsumableMappings { get; set; }
	/// <summary>In Venice.</summary>
	List<ICustomReportValueData> CustomReportValues { get; set; }
	bool DeltaGameReports { get; set; }
	bool HistoryDaily { get; set; }
	bool HistoryMonthly { get; set; }
	bool HistoryWeekly { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LegendaryDefaultGroup { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LegendaryDefaultSPGroup { get; set; }
	bool OutputProperties { get; set; }
	string PersistenceName { get; set; }
	CtrRef<IPersistenceRetentionPolicy> RetentionPolicy { get; set; }
	CtrRef<IPersistenceStatGroup> ServerDefaultGroup { get; set; }
	List<IPersistentValueTemplateData> Values { get; set; }
}
