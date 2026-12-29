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
	/// BWAoEAbility, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWAoEAbility :
		IBWActivatedAbility
	{
		/// <remarks>
		/// AoEParams: 'BWManualTargetingParams' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Radius: null, MinDistance: 0.1, MaxDistance: 20.0, StartingTargetingLocation: null, MaxTerrainDeflection: 0.0, CameraMode: null, TargetingVFX: null, PendingVFX: null, TargetingVFXScalingFactor: null, DetachCamera: true, AttachedAoE: false } in DAI.<br/>
		/// </remarks>
		IBWManualTargetingParams AoEParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
