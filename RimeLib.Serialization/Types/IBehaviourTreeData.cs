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
	/// BehaviourTreeData, declared in NFS12, PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, PVZGW1.<br/>
	/// </remarks>
	public interface IBehaviourTreeData :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Root: 'BTNodeData' in NFS12, PVZGW1.<br/>
		/// Flags: none in NFS12, PVZGW1.<br/>
		/// </remarks>
		IBTNodeData? Root
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
