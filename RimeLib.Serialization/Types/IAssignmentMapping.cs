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
	/// AssignmentMapping, declared in FC25, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAssignmentMapping :
		IDataContainer
	{
		/// <remarks>
		/// Assignment: 'CString' in FC25, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in Madden26.<br/>
		/// Default: "" in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		string Assignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BTree: 'BehaviorTreeData' in FC25, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC25, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IBehaviorTreeData? BTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// assignment: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string assignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
