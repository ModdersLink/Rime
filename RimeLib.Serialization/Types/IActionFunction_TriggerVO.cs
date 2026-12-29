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
	/// ActionFunction_TriggerVO, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_TriggerVO :
		IActionFunction
	{
		/// <remarks>
		/// ContinuousParameters: 'ActionStateVOParameter[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IActionStateVOParameter?> ContinuousParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoEvent: 'VoiceOverEvent' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVoiceOverEvent? VoEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'ActionStateVOParameter[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IActionStateVOParameter?> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
