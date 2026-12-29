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
	/// ListenTrigger_OptionHandoff, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 76 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerOwner: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerSide: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerIndex: -1 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_OptionHandoff :
		IListenTrigger
	{
		/// <remarks>
		/// DidQBHandoff: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool DidQBHandoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
