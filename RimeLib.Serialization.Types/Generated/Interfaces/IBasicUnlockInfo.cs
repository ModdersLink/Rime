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

/// <summary>BasicUnlockInfo, in Havana, Venice, Warsaw.</summary>
public interface IBasicUnlockInfo : IEbxSerializable
{
	List<string> AdditionalLicenses { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BypassLicenseCheckAllUnlocked { get; set; }
	uint Identifier { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IgnoreAllUnlocked { get; set; }
	List<string> Licenses { get; set; }
	/// <summary>In Warsaw.</summary>
	string PersistentStorageCode { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> PurchaseGates { get; set; }
	/// <summary>In Havana.</summary>
	uint PurchasePrice { get; set; }
	/// <summary>In Havana.</summary>
	string SPBattlepackCalendarLicense { get; set; }
	string StringId { get; set; }
	/// <summary>In Havana.</summary>
	uint SubCategoryIdentifier { get; set; }
	GUID UnlockGuid { get; set; }
	uint UnlockScore { get; set; }
}
