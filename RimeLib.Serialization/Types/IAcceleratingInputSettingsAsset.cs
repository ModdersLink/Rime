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
	/// AcceleratingInputSettingsAsset, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IAcceleratingInputSettingsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Curve: 'FloatCurveAsset' in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IFloatCurveAsset? Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialDelay: 'Float32' in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | LayoutImmutable in Madden25, Morrison, Talladega.<br/>
		/// Default: 0.3 in Dingo, Dingo_1.0.32.5, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float InitialDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatInterval: 'Float32' in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | LayoutImmutable in Madden25, Morrison, Talladega.<br/>
		/// Default: 0.1 in Dingo, Dingo_1.0.32.5, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float RepeatInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | LayoutImmutable in Madden25, Morrison, Talladega.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool AccelerationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
