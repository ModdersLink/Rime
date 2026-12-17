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

/// <summary>PersistenceSettings, in Havana, Venice, Warsaw.</summary>
public interface IPersistenceSettings : ISystemSettings
{
	/// <summary>In Venice.</summary>
	CtrRef<IPlayerTypeProfile> CoopProfile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPersistenceData> CoopTemplate { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ILicenseConfiguration> LicenseConfig { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IPlayerTypeProfile> MPProfile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPersistenceData> MultiplayerTemplate { get; set; }
	CtrRef<IPointSystemParamsAsset> PointSystemParams { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IRankParamsAsset> RankParams { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IPlayerTypeProfile> SPProfile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPersistenceData> SingleplayerTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISkillLevelParameters> SkillLevelParams { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IStatCategoryTreeCollection> StatCategoryTreeCollection { get; set; }
}
