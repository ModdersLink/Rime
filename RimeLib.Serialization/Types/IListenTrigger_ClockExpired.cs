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
	/// ListenTrigger_ClockExpired, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 18 in Madden25, 20 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_ClockExpired :
		IListenTrigger
	{
		/// <remarks>
		/// ClockType: 'ClockTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		ClockTypeEnum ClockType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
