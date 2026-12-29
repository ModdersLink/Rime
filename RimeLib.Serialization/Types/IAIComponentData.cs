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
	/// AIComponentData, declared in Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IAIComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// Tree: 'BehaviourTreeData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IBehaviourTreeData? Tree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartThinkingImmediately: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool StartThinkingImmediately
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegisterWithAIManager: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool RegisterWithAIManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
