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
	/// PA2AttitudeEntityDataTemplate, declared in Beyond, FC25, FC26, Glacier, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPA2AttitudeEntityDataTemplate :
		ITemplate
	{
		/// <remarks>
		/// Attitude: 'PA2AttitudeAsset' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		IPA2AttitudeAsset? Attitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAttitude: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool HasAttitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
