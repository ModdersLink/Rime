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

/// <summary>PackagingRule, in Venice.</summary>
public interface IPackagingRule : IAsset
{
	/// <summary>In Venice.</summary>
	bool CanTargetSelf { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 DebugColor { get; set; }
}
