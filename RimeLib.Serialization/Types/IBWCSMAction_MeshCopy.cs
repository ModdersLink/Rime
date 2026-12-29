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
	/// BWCSMAction_MeshCopy, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_MeshCopy :
		IBWCSMAction
	{
		/// <remarks>
		/// Options: 'MeshCopyOptions' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { SpawnRateOverTime: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, LifetimeOverTime: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, CopyDelayOverTime: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Offset: { x: 0.0, y: 0.0, z: 0.0 }, OffsetOverTime: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, YawOverTime: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, MaxCopies: 1, SpawnRate: 1.0, Lifetime: 1.0, LifetimeIndex: 0, CopyDelay: 0.0, CopyDelayIndex: 0, OffsetIndex: 0, YawDegrees: 0.0, YawIndex: 0, VariationName: "", ShaderTechnique: -1, ShaderParameters: null, Animations: null, AnimationUsage: 0, MeshSource: null, Transform: null, NormalizeTime: true, LocalSpace: false } in DAI.<br/>
		/// </remarks>
		IMeshCopyOptions Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
