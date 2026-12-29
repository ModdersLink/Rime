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
	/// DiceObstructionOverridesNodeConfigData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceObstructionOverridesNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// Settings: 'DiceObstructionObjectSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxObstructionDistance: 400.0, MaxInactiveTime: 0.2, MultiStageRaycastsSecondStageScalar: 0.85, MultiStageRaycastsFirstStageAngle: 0.0, UncenteredRaycasts: 9, MaxObjectRaycastsPerFrame: 1, RelativeVelocityThreshold: 5.0, MaxObjectFirstFrameRaycasts: 1, FirstCenterRaycastRelevance: 1.0, MultiStageRaycastsMaxObstruction: 1.0, MultiStageRaycastsAttackSpeed: 5.0, CenterRaycastRelevance: 1.0, MultiStageRaycastsOuterDistance: 0.0, MultiStageRaycastsReleaseSpeed: 5.0 } in Glacier.<br/>
		/// </remarks>
		IDiceObstructionObjectSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeSettings: 'DiceObstructionShapeSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { DebugColor: { X: 1.0, Y: 0.7, Z: 0.0, w: 0.25 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, HalfExtents: { X: 0.5, Y: 0.5, Z: 0.5 }, Shape: 0, Radius: 1.0, _field_0xb8c38dc4: false } in Glacier.<br/>
		/// </remarks>
		IDiceObstructionShapeSettings ShapeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
