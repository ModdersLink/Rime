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
	/// LayerVisibility, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ILayerVisibility
	{
		/// <remarks>
		/// RasterId: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint RasterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'PlatformScalableBool' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Ios: false, Linux: false, Default: false, Xbsx: false, Android: false, Nx: false, Osx: false, Ps4: false, Xb1: false, Ps5: false, Sprout: false } in Dingo, { Ios: false, Linux: false, Osx: false, Ps5: false, Nx: false, Default: false, Android: false, Xb1: false, Sprout: false, Ps4: false, Xbsx: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableBool Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
