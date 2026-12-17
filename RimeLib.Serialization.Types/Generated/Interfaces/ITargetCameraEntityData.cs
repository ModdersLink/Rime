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

/// <summary>TargetCameraEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITargetCameraEntityData : ICameraEntityBaseData
{
	CtrRef<ITargetCameraData> Camera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FOV { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform OffsetTransform { get; set; }
}
