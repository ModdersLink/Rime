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
	/// QueueActionData, declared in Beyond, FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden26.<br/>
	/// Default of ExpressionActionTreeActionData.ControlsLifetime: false in Beyond.<br/>
	/// </remarks>
	public interface IQueueActionData :
		IExpressionActionTreeActionData,
		IActionData
	{
		/// <summary>
		/// The type of QueueActionData.Branch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEATBranchReference?: 'EATBranchReference' from Beyond.<br/>
		/// IESMBranchReference?: 'ESMBranchReference' from FC25, FC26, Madden26.<br/>
		/// </remarks>
		public union BranchUnion(IEATBranchReference?, IESMBranchReference?);

		/// <summary>
		/// The type of QueueActionData.Priority, which differs between games.
		/// </summary>
		/// <remarks>
		/// EATQueuePriority: 'EATQueuePriority' from Beyond.<br/>
		/// ESMQueuePriority: 'ESMQueuePriority' from FC25, FC26, Madden26.<br/>
		/// </remarks>
		public union PriorityUnion(EATQueuePriority, ESMQueuePriority);

		/// <remarks>
		/// Branch: 'EATBranchReference' in Beyond, 'ESMBranchReference' in FC25, FC26, Madden26.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden26.<br/>
		/// </remarks>
		BranchUnion Branch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'EATQueuePriority' in Beyond, 'ESMQueuePriority' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in Beyond, FC25, FC26, Madden26.<br/>
		/// </remarks>
		new PriorityUnion Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
