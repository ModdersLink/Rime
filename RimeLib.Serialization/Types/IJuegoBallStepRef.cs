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
	/// JuegoBallStepRef, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoBallStepRef :
		IDataContainer
	{
		/// <remarks>
		/// StepEndInfo: 'JuegoStepEndInfo' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { StepEndTrigger: 1, StepEndDelayTicks: 180 } in FC26.<br/>
		/// </remarks>
		IJuegoStepEndInfo StepEndInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
