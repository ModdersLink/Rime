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
	/// BehavioralSoundGenerator, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBehavioralSoundGenerator :
		IAsset
	{
		/// <remarks>
		/// Entries: 'BehavioralSoundGeneratorEntry[]' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IBehavioralSoundGeneratorEntry?> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchematicsParameters: 'BehavioralSoundSchematicsParameter[]' in Excalibur, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IBehavioralSoundSchematicsParameter?> SchematicsParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
