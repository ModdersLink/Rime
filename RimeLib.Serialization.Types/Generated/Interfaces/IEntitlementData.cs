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

/// <summary>EntitlementData, in Havana, Venice, Warsaw.</summary>
public interface IEntitlementData : IEbxSerializable
{
	string EntitlementTag { get; set; }
	string GroupName { get; set; }
	string License { get; set; }
	string ProductId { get; set; }
	string ProjectId { get; set; }
	EntitlementType UsageType { get; set; }
	bool VerifyOwnership { get; set; }
}
