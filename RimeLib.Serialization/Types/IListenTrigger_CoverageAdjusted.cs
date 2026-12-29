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
	/// ListenTrigger_CoverageAdjusted, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 20 in Madden25, 22 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_CoverageAdjusted :
		IListenTrigger
	{
		/// <remarks>
		/// Technique: 'DefCoverageAdjustmentEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		DefCoverageAdjustmentEnum Technique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
