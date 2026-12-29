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
	/// RimeBlurKernelSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IRimeBlurKernelSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PerPass: 'RimeBlurNamedPassSettings[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IRimeBlurNamedPassSettings> PerPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Default: 'RimeBlurPassSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { BlurKernelSize: 7, BlurDownsamplePercent: 0.5 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRimeBlurPassSettings Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
