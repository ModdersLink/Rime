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

/// <summary>PhantomComponentData, in Havana, Venice, Warsaw.</summary>
public interface IPhantomComponentData : IComponentData
{
	IAntRef AsyncQueryPointerAsset { get; set; }
	Vec3 BoxSize { get; set; }
	IAntRef EnableTrajectoryOverride { get; set; }
	IAntRef TrajectoryOverride { get; set; }
}
