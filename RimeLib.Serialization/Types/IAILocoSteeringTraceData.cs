///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// AILocoSteeringTraceData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IAILocoSteeringTraceData
	{
		/// <remarks>
		/// NavPath: 'AILocoNavPathTraceData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { P0: { x: 0.0, y: 0.0, z: 0.0 }, V0: { x: 0.0, y: 0.0, z: 0.0 }, OrientTargetPos: { x: 0.0, y: 0.0, z: 0.0 }, ExternalVelocity: { x: 0.0, y: 0.0, z: 0.0 }, FlexSpace: null, Corners: null, Path: null, MovementModeString: "", PostBlendPath: null, Segments: null, PreBlendPath: null, LastSegmentPassed: 0, CurrentFacing: 0.0, PathTransitionState: 0, TopSpeed: 0.0, MovementMode: 0, LastCornerEntered: 0, BlendRatio: -1.0, OrientationMode: 0, LastSegmentEntered: 0, LastCornerPlanesPassed: 0, LastCornerPassed: 0, FollowSpeedMultiplier: 0.0 } in Morrison.<br/>
		/// </remarks>
		IAILocoNavPathTraceData NavPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextVelocity: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 NextVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryPosition: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 EntryPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugStrings: 'CString[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<string> DebugStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string AssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationMode: 'OrientMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		OrientMode OrientationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSpeed: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float CurrentSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataRealm: 'Realm' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		Realm DataRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
