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
	/// TargetingTargetAdhesionControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ITargetingTargetAdhesionControllerData :
		ILogicControllerData
	{
		/// <remarks>
		/// TargetingTargetMinimumDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float TargetingTargetMinimumDistance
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
	}
}
