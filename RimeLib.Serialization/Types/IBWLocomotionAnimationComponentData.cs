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
	/// BWLocomotionAnimationComponentData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWLocomotionAnimationComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AnimationBinding: 'BWLocomotionAnimationComponentBinding' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Accelleration: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stopping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationalAccelleration: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationalSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI.<br/>
		/// </remarks>
		IBWLocomotionAnimationComponentBinding AnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoppingThreshold: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -12.0 in DAI.<br/>
		/// </remarks>
		float StoppingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
