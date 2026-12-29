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
	/// ActionFunction_PlaySoundEvent, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_PlaySoundEvent :
		IActionFunctionEvent
	{
		/// <remarks>
		/// PlaySoundData: 'PlaySoundData' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Position: null, Sound: null, StartEvent: null, Parameters: null } in Beyond, { StartEvent: null, _field_0x38ce971c: null, Sound: null, Parameters: null, Transform: null } in Dingo, { Parameters: null, _field_0x6a8a665a: null, Sound: null, StartEvent: null, Transform: null } in Dingo_1.0.32.5, { Parameters: null, Position: null, Sound: null, StartEvent: null } in Glacier.<br/>
		/// </remarks>
		IPlaySoundData PlaySoundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
