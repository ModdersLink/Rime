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
	/// AIActorData, declared in NFS12, PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, PVZGW1.<br/>
	/// </remarks>
	public interface IAIActorData :
		IAsset
	{
		/// <remarks>
		/// BehaviourTree: 'BehaviourTreeData' in NFS12, PVZGW1.<br/>
		/// Flags: none in NFS12, PVZGW1.<br/>
		/// </remarks>
		IBehaviourTreeData? BehaviourTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPausedWhenActivated: 'Boolean' in NFS12, PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, PVZGW1.<br/>
		/// Default: true in NFS12, PVZGW1.<br/>
		/// </remarks>
		bool IsPausedWhenActivated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
