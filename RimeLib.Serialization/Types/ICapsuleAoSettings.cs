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
	/// CapsuleAoSettings, declared in Dingo, Dingo_1.0.32.5, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Morrison.<br/>
	/// </remarks>
	public interface ICapsuleAoSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PlatformMaxCapsules: 'PlatformScalableInt' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Default: { Ios: 256, Linux: 256, Default: 256, Xbsx: 256, Android: 256, Nx: 256, Osx: 256, Ps4: 256, Xb1: 256, Ps5: 256, Sprout: 256 } in Dingo, { Ios: 256, Linux: 256, Osx: 256, Ps5: 256, Nx: 256, Default: 256, Android: 256, Xb1: 256, Sprout: 256, Ps4: 256, Xbsx: 256 } in Dingo_1.0.32.5, { Ios: 1024, Nx: 1024, Default: 1024, Stadia: 1024, Android: 1024, Ps5: 1024, Xbsx: 1024, Osx: 1024, Ps4: 1024, Linux: 1024, Xb1: 1024 } in Morrison.<br/>
		/// </remarks>
		IPlatformScalableInt PlatformMaxCapsules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleRadiusCullFactor: 'Float32' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.5 in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		float CapsuleRadiusCullFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCapsules: 'Int32' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1024 in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		int MaxCapsules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleAoCombineTechnique: 'CapsuleAoCombineTechnique' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		CapsuleAoCombineTechnique CapsuleAoCombineTechnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleAoWindowedThreshold: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.025 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float CapsuleAoWindowedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumTilesY: 'Int32' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 32 in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		int NumTilesY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumTilesX: 'Int32' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 32 in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		int NumTilesX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapsuleAoPenetrateTechnique: 'CapsuleAoPenetrateTechnique' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		CapsuleAoPenetrateTechnique CapsuleAoPenetrateTechnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineWithExistingAo: 'Boolean' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		bool CombineWithExistingAo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineAoTechnique: 'CapsuleAoCombineTechnique' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		CapsuleAoCombineTechnique CombineAoTechnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionCutoff: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.025 in Morrison.<br/>
		/// </remarks>
		float OcclusionCutoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncComputeEnable: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AsyncComputeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
