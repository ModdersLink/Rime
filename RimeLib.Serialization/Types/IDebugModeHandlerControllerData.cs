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
	/// DebugModeHandlerControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ExtendedControllerData.ActionHandler: false in Contact.<br/>
	/// </remarks>
	public interface IDebugModeHandlerControllerData :
		ILogicControllerData
	{
		/// <remarks>
		/// ActivationIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 262 in Contact.<br/>
		/// </remarks>
		InputTreeIntent ActivationIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModeGroups: 'DebugModeHandlerControllerModeGroupData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IDebugModeHandlerControllerModeGroupData> ModeGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
