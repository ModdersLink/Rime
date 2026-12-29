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
	/// CraniumCommonAdjustments, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumCommonAdjustments
	{
		/// <remarks>
		/// Recolor: 'CraniumDecalRecolorAdjustments' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { RecolorTertiary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorPrimary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorSecondary: { x: 1.0, y: 1.0, z: 1.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDecalRecolorAdjustments Recolor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'CraniumTransform2D' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 } in FC25.<br/>
		/// </remarks>
		ICraniumTransform2D Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
