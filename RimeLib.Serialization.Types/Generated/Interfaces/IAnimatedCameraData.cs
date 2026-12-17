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

/// <summary>AnimatedCameraData, in Venice, Warsaw.</summary>
public interface IAnimatedCameraData : ICameraData
{
	/// <summary>In Venice, Warsaw.</summary>
	string CameraBone { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FovBone { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISkeletonAsset> Skeleton { get; set; }
}
