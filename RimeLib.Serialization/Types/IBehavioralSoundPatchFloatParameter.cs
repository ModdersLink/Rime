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
	/// BehavioralSoundPatchFloatParameter, declared in Beyond, Excalibur, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IBehavioralSoundPatchFloatParameter :
		IDataContainer
	{
		/// <remarks>
		/// SourceParameter: 'CString' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Default: "" in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		string SourceParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterValue: 'Float32' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		float ParameterValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggeringModes: 'BWSParameterTriggeringModeType[]' in Excalibur, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IBWSParameterTriggeringModeType?> TriggeringModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
