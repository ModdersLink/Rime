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
	/// DiceUIFlowNavigationStateNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIFlowNavigationStateNode :
		IDiceUIFlowStateNode
	{
		/// <remarks>
		/// TitleSid: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string TitleSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentNavigationNode: 'DiceUIFlowNavigationStateNode' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		new IDiceUIFlowNavigationStateNode? ParentNavigationNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
