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

/// <summary>SprayTagComponentData, in Havana.</summary>
public interface ISprayTagComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float ApplicationDistanceMax { get; set; }
	/// <summary>In Havana.</summary>
	IMaterialDecl MaterialPair { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SprayEffect { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SpraySoundAsset { get; set; }
}
