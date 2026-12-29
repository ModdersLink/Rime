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
	/// ActionFunction_CheckLeapAlongPathOpportunity, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_CheckLeapAlongPathOpportunity :
		IActionFunctionEvent
	{
		/// <remarks>
		/// LeapVariantParams: 'LeapVariantParams' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ILeapVariantParams? LeapVariantParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeapAlongPathParams: 'LeapAlongPathParams' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MinShortcutRatio: 0.5, MinLandingDistFromFutureLink: 5.0, MinLaunchPathDistanceFromGoal: 15.0, MinLandingPathDistanceFromGoal: 10.0 } in Beyond.<br/>
		/// </remarks>
		ILeapAlongPathParams LeapAlongPathParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
