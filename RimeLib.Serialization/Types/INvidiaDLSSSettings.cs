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
	/// NvidiaDLSSSettings, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface INvidiaDLSSSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ModelPreset: 'DLSSModelPreset' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		DLSSModelPreset ModelPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DdcDirtyVersion: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint DdcDirtyVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
