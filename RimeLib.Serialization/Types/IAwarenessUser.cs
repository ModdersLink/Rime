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
	/// AwarenessUser, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IAwarenessUser :
		IDataContainer
	{
		/// <remarks>
		/// PositionToEvaluate: 'TransformProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITransformProvider? PositionToEvaluate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugColor: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 DebugColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserPosition: 'TransformProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITransformProvider? UserPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBindings: 'AwarenessUserAntBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { RollRangeSpace: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PitchRangeSpace: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsAnyValidPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IKPositionModelSpace: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IKOrientationModelSpace: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, YawRangeSpace: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		IAwarenessUserAntBinding AntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawMinAngle: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float YawMinAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchMaxAngle: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float PitchMaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchMinAngle: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float PitchMinAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachableDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float ReachableDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawMaxAngle: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float YawMaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
