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
	/// ExecutionTrigger_HighlightReceiverProp, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 10 in Madden25.<br/>
	/// </remarks>
	public interface IExecutionTrigger_HighlightReceiverProp :
		IExecutionTrigger
	{
		/// <remarks>
		/// PropReceiverIndexes: 'Int32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<int> PropReceiverIndexes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighlightAction: 'PropHighlightActionTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		PropHighlightActionTypeEnum HighlightAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighlightColor: 'Color32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { red: 255, green: 255, blue: 255, alpha: 255 } in Madden25.<br/>
		/// </remarks>
		IColor32 HighlightColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
