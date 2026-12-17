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

/// <summary>EntitlementQuery, in Havana, Venice, Warsaw.</summary>
public interface IEntitlementQuery : IAsset
{
	string EntitlementTag { get; set; }
	List<IEntitlementData> EntitlementsData { get; set; }
	List<string> GroupNames { get; set; }
	GamePlatform Platform { get; set; }
	string ProductId { get; set; }
	string ProjectId { get; set; }
}
