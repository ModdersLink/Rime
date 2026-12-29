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
	/// AnimationCurveControllerAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IAnimationCurveControllerAsset :
		IControllerAsset
	{
		/// <remarks>
		/// SubjectControllerAsset: 'ControllerAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// </remarks>
		IControllerAsset? SubjectControllerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Curves: 'DofAnimationCurvesAsset[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IDofAnimationCurvesAsset?> Curves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighestTickWithCurvePoint: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// </remarks>
		float HighestTickWithCurvePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveAnimationCurve: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// </remarks>
		bool AdditiveAnimationCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
