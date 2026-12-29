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
	/// AimAssistZoomSnapData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IAimAssistZoomSnapData :
		IAimAssistData
	{
		/// <remarks>
		/// MaxAngleToTargetProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxAngleToTargetProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationAimAssists: 'AimAssistZoomSnapAimAsssistData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAimAssistZoomSnapAimAsssistData?> ActivationAimAssists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideActions: 'OverrideActionDataContainer[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IOverrideActionDataContainer?> OverrideActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
