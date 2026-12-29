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
	/// ExecutionTrigger_ShowGameplayTip, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 33 in Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_ShowGameplayTip :
		IExecutionTrigger
	{
		/// <remarks>
		/// TipTitle: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: "" in Madden26.<br/>
		/// </remarks>
		string TipTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TipMessage: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: "" in Madden26.<br/>
		/// </remarks>
		string TipMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenPositionPct: 'Vec2' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden26.<br/>
		/// </remarks>
		IVec2 ScreenPositionPct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToShow: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float TimeToShow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
