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
	/// BehavioralSoundData, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBehavioralSoundData :
		IDataContainer
	{
		/// <remarks>
		/// RuntimeParameters: 'BehavioralSoundPatchFloatParameter[]' in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IBehavioralSoundPatchFloatParameter?> RuntimeParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugName: 'CString' in Excalibur, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Morrison, Talladega.<br/>
		/// Default: "*Run debug data build*" in Excalibur, Morrison.<br/>
		/// </remarks>
		string DebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
