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
	/// ExecutionTrigger, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger :
		IDataContainer
	{
		/// <remarks>
		/// ExecutionTriggerType: 'ExecutionTriggerEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		ExecutionTriggerEnum ExecutionTriggerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIndex: 'PlayerIndexEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		PlayerIndexEnum PlayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerTargetType: 'TriggerTargetEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		TriggerTargetEnum TriggerTargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerSide: 'Side' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		Side PlayerSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
