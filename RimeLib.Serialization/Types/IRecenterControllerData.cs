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
	/// RecenterControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IRecenterControllerData :
		ILogicControllerData
	{
		/// <remarks>
		/// YawAxisData: 'RecenterAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Default: 0.0, Enabled: true } in Contact.<br/>
		/// </remarks>
		IRecenterAxisData YawAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAxisData: 'RecenterAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Default: 0.0, Enabled: true } in Contact.<br/>
		/// </remarks>
		IRecenterAxisData PitchAxisData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Treshold: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 15.0 in Contact.<br/>
		/// </remarks>
		float Treshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interpolator: 'ValueInterpolatorData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueInterpolatorData? Interpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionHandler: 'ConditionHandlerData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConditionHandlerData? ConditionHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecenterSpeedModifierHandler: 'ValueModifierHandlerData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueModifierHandlerData? RecenterSpeedModifierHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
