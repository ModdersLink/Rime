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
	/// ListenTrigger_LinebackersShifted, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 58 in Madden25, 61 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_LinebackersShifted :
		IListenTrigger
	{
		/// <remarks>
		/// LineBackerAdjustment: 'LineBackerAdjustmentEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		LineBackerAdjustmentEnum LineBackerAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
