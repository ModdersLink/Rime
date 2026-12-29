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
	/// BTExpressionTaskNode, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// Default of BTNodeData.NodeType: 29 in FC25, FC26, Glacier, Madden25, Madden26, 26 in Kingston.<br/>
	/// </remarks>
	public interface IBTExpressionTaskNode :
		IBTNodeData
	{
		/// <remarks>
		/// Eval: 'TaskDelegateContainer' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		ITaskDelegateContainer? Eval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
