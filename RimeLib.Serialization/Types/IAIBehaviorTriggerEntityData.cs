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
	/// AIBehaviorTriggerEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAIBehaviorTriggerEntityData :
		IAreaTriggerEntityData
	{
		/// <remarks>
		/// Behavior: 'BehaviourTreeData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IBehaviourTreeData? Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BroadcastRecipients: 'EActorRole' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		EActorRole BroadcastRecipients
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoleFilter: 'EActorRole' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 2 in NFS12.<br/>
		/// </remarks>
		EActorRole RoleFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Broadcast: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool Broadcast
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFilterRole: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool UseFilterRole
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChangeRecipientTarget: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool ChangeRecipientTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
