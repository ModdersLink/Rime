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
	/// LodParam, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ILodParam
	{
		/// <remarks>
		/// PlayerCoverageScaleFactor: 'PlatformScalableFloat' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26.<br/>
		/// </remarks>
		IPlatformScalableFloat PlayerCoverageScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// coverage_2: 'LodValue' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { high: 0.0, low: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		ILodValue coverage_2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// coverage_0: 'LodValue' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { high: 0.0, low: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		ILodValue coverage_0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// coverage_1: 'LodValue' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { high: 0.0, low: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		ILodValue coverage_1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFxMaterial: 'RenderFxMaterial' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26.<br/>
		/// </remarks>
		RenderFxMaterial RenderFxMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
