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
	/// ActionSpawnerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IActionSpawnerData :
		IDataContainer
	{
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
		/// Action: 'ActionDataContainer' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IActionDataContainer? Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
