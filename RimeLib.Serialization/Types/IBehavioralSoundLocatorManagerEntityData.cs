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
	/// BehavioralSoundLocatorManagerEntityData, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBehavioralSoundLocatorManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Behaviors: 'BehavioralSoundData[]' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IBehavioralSoundData?> Behaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehavioralSoundGenerators: 'BehavioralSoundGenerator[]' in Excalibur, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IBehavioralSoundGenerator?> BehavioralSoundGenerators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
