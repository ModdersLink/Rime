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

/// <summary>AnimatedPointCloudComponentData, in Venice, Warsaw.</summary>
public interface IAnimatedPointCloudComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAnimatedPointCloudAsset> PointCloud { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StartPaused { get; set; }
}
