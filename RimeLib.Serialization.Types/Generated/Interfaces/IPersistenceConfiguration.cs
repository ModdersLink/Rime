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

/// <summary>PersistenceConfiguration, in Havana, Venice, Warsaw.</summary>
public interface IPersistenceConfiguration : IAsset
{
	CtrRef<IPlayerTypeProfile> CoopProfile { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ILicenseConfiguration> LicenseConfig { get; set; }
	CtrRef<IPlayerTypeProfile> MPProfile { get; set; }
	CtrRef<IPointSystemParamsAsset> PointSystemParams { get; set; }
	CtrRef<IPlayerTypeProfile> SPProfile { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IStatCategoryTreeCollection> StatCategoryTreeCollection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IXdpExportAsset> XdpExport { get; set; }
}
