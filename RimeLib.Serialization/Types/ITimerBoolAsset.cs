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
	/// TimerBoolAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ITimerBoolAsset :
		IValueAsset
	{
		/// <summary>
		/// The type of TimerBoolAsset.TimerFloat, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITimerFloatValueAsset?: 'TimerFloatValueAsset' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Void: 'Void' from Madden25.<br/>
		/// </remarks>
		public union TimerFloatUnion(ITimerFloatValueAsset?, Void);

		/// <remarks>
		/// TimerFloat: 'TimerFloatValueAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison, 'Void' in Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		TimerFloatUnion TimerFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
