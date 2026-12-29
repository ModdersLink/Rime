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
	/// ClampNodeConfigData, declared in Beyond, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IClampNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// ClampMin: 'Float32' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		float ClampMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampMax: 'Float32' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ClampMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
