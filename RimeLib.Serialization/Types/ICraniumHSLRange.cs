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
	/// CraniumHSLRange, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumHSLRange
	{
		/// <remarks>
		/// Lightness: 'CraniumLightnessRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { LightnessMin: 0.0, LightnessMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumLightnessRange Lightness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hue: 'CraniumHueRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { HueMin: 0.0, HueMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHueRange Hue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Saturation: 'CraniumSaturationRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { SaturationMin: 0.0, SaturationMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumSaturationRange Saturation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
