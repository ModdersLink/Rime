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

/// <summary>AntProjectAsset, in Havana, Venice, Warsaw.</summary>
public interface IAntProjectAsset : IAsset
{
	string AntNativeProjectName { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IAntPackageAsset> PackageAssets { get; set; }
	int ProjectId { get; set; }
	IAntRef SceneOp { get; set; }
}
