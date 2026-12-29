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
	/// ListenTrigger_GameplayStateChanged, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 51 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_GameplayStateChanged :
		IListenTrigger
	{
		/// <remarks>
		/// GameplayState: 'FootballGameplayStateEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		FootballGameplayStateEnum GameplayState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireOnEnter: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: true in Madden26.<br/>
		/// </remarks>
		bool FireOnEnter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
