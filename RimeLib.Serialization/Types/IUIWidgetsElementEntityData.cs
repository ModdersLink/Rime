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
	/// UIWidgetsElementEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIWidgetsElementEntityData :
		IUIElementEntityData,
		IRimeElementBaseData
	{
		/// <remarks>
		/// MouseBehaviorData: 'UIWidgetsMouseBehaviorDataBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUIWidgetsMouseBehaviorDataBase? MouseBehaviorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioInterface: 'UIWidgetsAudioInterfaceElementData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IUIWidgetsAudioInterfaceElementData? AudioInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
