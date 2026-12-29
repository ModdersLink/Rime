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
	/// UIReticleDataWrapper, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIReticleDataWrapper :
		IDataContainer
	{
		/// <remarks>
		/// ReticleData: 'UIReticleData' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { NormalizedScreenSize: { x: 0.0, y: 0.0 }, MaxShotsPerBurst: 0, FirstZoomMagnification: 0.0, MaxTargetCount: 0, AmmoInClip: 0, CurrentTargetCount: 0, ZoomLevelCount: 0, LowAmmoCount: 0, FirstPersonZoomLevelCount: 0, SecondZoomMagnification: 0.0, SpareAmmo: 0, IsZoomed: false, IsScoped: false } in Morrison.<br/>
		/// </remarks>
		IUIReticleData ReticleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
