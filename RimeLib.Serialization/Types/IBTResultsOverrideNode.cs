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
	/// BTResultsOverrideNode, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBTResultsOverrideNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// FailValue: 'ENodeState' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, 1 in Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ENodeState FailValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuccessValue: 'ENodeState' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in FC25, FC26, 2 in Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ENodeState SuccessValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunningValue: 'ENodeState' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2 in FC25, FC26, 3 in Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ENodeState RunningValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
