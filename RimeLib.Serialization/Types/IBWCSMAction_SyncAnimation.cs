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
	/// BWCSMAction_SyncAnimation, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_SyncAnimation :
		IBWCSMAction
	{
		/// <remarks>
		/// ReactionState: 'BWCSMStateBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWCSMStateBase? ReactionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SyncEntity: 'EntityProvider' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IEntityProvider? SyncEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionStateRef: 'CSMStateReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICSMStateReference? ReactionStateRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
