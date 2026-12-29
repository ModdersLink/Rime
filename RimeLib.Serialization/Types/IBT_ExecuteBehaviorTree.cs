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
	/// BT_ExecuteBehaviorTree, declared in Contact, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2.<br/>
	/// </remarks>
	public interface IBT_ExecuteBehaviorTree :
		IBTTaskFunc
	{
		/// <remarks>
		/// BehaviorTree: 'BehaviorTreeData' in Contact, PVZGW2.<br/>
		/// Flags: none in Contact, PVZGW2.<br/>
		/// </remarks>
		IBehaviorTreeData? BehaviorTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'BTParameter[]' in Contact, PVZGW2.<br/>
		/// Flags: none in Contact, PVZGW2.<br/>
		/// </remarks>
		IList<IBTParameter?> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
