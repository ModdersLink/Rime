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
	/// SolidColorOverlay, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ISolidColorOverlay :
		IObjectOverlayFilter,
		IVariableDepthStateOverlayFilter
	{
		/// <remarks>
		/// Thickness: 'UInt32' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Default: 2 in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		uint Thickness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderOutline: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool RenderOutline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BiasForDepthFail: 'Boolean' in FC25, Kingston, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: false in FC25, Kingston, Madden25.<br/>
		/// </remarks>
		bool BiasForDepthFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
