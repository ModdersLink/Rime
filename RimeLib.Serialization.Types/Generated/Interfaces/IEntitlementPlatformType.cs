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

/// <summary>EntitlementPlatformType, in Warsaw.</summary>
public interface IEntitlementPlatformType : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	EntitlementType EntitlementType { get; set; }
	/// <summary>In Warsaw.</summary>
	GamePlatform Platform { get; set; }
}
