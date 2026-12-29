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
	/// UIUserEvent, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IUIUserEvent
	{
		/// <remarks>
		/// EventName: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string EventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowAction: 'UIFlowNavigatorAction' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 19 in NFS12.<br/>
		/// </remarks>
		UIFlowNavigatorAction FlowAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
