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

/// <summary>PersistentValueTemplateData, in Havana, Venice, Warsaw.</summary>
public interface IPersistentValueTemplateData : IEbxSerializable
{
	bool ClubStat { get; set; }
	PersistentValueDataType DataType { get; set; }
	float DefaultFloatValue { get; set; }
	/// <summary>In Venice.</summary>
	int DefaultIntValue { get; set; }
	string DefaultValue { get; set; }
	/// <summary>In Havana.</summary>
	bool Export { get; set; }
	/// <summary>In Venice.</summary>
	bool ForceIntoTemplate { get; set; }
	/// <summary>In Venice.</summary>
	AwardGroup Group { get; set; }
	PersistentValueHistoryType HistoryType { get; set; }
	/// <summary>In Havana.</summary>
	bool LegendaryClone { get; set; }
	string Name { get; set; }
	PersistentValueType ValueType { get; set; }
}
