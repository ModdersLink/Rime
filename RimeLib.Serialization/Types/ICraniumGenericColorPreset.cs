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
	/// CraniumGenericColorPreset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumGenericColorPreset :
		ICraniumColorPreset
	{
		/// <remarks>
		/// HSL: 'CraniumAdjustmentHSL' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumAdjustmentHSL HSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
