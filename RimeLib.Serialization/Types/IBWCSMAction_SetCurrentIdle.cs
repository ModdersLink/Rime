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
	/// BWCSMAction_SetCurrentIdle, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetCurrentIdle :
		IBWCSMAction
	{
		/// <remarks>
		/// NewIdleState: 'BWCSMStateBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWCSMStateBase? NewIdleState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewIdleStateRef: 'CSMStateReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICSMStateReference? NewIdleStateRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
