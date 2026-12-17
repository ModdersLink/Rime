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

/// <summary>SubWorldData, in Havana, Venice, Warsaw.</summary>
public interface ISubWorldData : ISpatialPrefabBlueprint
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AutoAssetCollector { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4aSubLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4bSubLevel { get; set; }
	bool IsPs3SubLevel { get; set; }
	bool IsWin32SubLevel { get; set; }
	bool IsXenonSubLevel { get; set; }
	/// <summary>In Havana.</summary>
	int OffscreenDecalTextureEntryCount { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IRegistryContainer> RegistryContainer { get; set; }
	bool RememberStateOnStreamOut { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMaterialGridData> RuntimeMaterialGrid { get; set; }
}
