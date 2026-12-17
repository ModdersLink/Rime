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

/// <summary>AnimatedPointCloudAsset, in Venice, Warsaw.</summary>
public interface IAnimatedPointCloudAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IMeshAsset> MeshAsset { get; set; }
	/// <summary>In Warsaw.</summary>
	ResourceRef Resource { get; set; }
}
