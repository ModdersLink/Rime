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
	/// ExecutionTrigger_SetPlayerIdleState, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 31 in Madden25, 32 in Madden26.<br/>
	/// Default of ExecutionTrigger.TriggerTargetType: 1 in Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_SetPlayerIdleState :
		IExecutionTrigger
	{
		/// <remarks>
		/// SelectionsByIndex: 'PlayerSelectionBySideAndIndex[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<IPlayerSelectionBySideAndIndex> SelectionsByIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserIndices: 'MiniGameUserIndexEnum[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<MiniGameUserIndexEnum> UserIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideToIdle: 'Side' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 255 in Madden25.<br/>
		/// </remarks>
		Side SideToIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionStyle: 'PlayerSelectionStyleEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		PlayerSelectionStyleEnum SelectionStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetToIdle: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool SetToIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
