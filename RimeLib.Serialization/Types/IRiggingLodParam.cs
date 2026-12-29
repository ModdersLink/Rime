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
	/// RiggingLodParam, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IRiggingLodParam
	{
		/// <remarks>
		/// Coverages: 'RiggingLodValue[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IRiggingLodValue> Coverages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCoverageScaleFactor: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5, { Default: 1.0, Ios: 1.0, Ps5: 1.0, Nx: 1.0, Ps4: 1.0, Xbsx: 1.0, Linux: 1.0, Xb1: 1.0, Android: 1.0, Osx: 1.0 } in FC25, { Ios: 1.0, Default: 1.0, Xbsx: 1.0, Osx: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0, Nx: 1.0, Ps4: 1.0, Android: 1.0, Linux: 1.0 } in FC26, Madden26, { Xb1: 1.0, Ios: 1.0, Ps5: 1.0, Default: 1.0, Xbsx: 1.0, Linux: 1.0, Sprout: 1.0, Android: 1.0, Nx: 1.0, Ps4: 1.0, Osx: 1.0 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableFloat PlayerCoverageScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendLods: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool BlendLods
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
