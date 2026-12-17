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

/// <summary>InspectEntityData, in Venice, Warsaw.</summary>
public interface IInspectEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef AnimationSignal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ITargetCameraData> Cameras { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 CenterOffset { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxLookAtHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinLookAtHeight { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string UIName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IInspectViewPointData> ViewPoints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZoomScrollAcceleration { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZoomScrollSpeed { get; set; }
}
