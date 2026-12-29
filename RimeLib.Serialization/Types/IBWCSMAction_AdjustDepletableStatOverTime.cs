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
	/// BWCSMAction_AdjustDepletableStatOverTime, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_AdjustDepletableStatOverTime :
		IBWCSMAction
	{
		/// <remarks>
		/// Stat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? Stat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdjustmentRate: 'FloatProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFloatProvider? AdjustmentRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableRegeneration: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool DisableRegeneration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPercentageOfMaxValue: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool IsPercentageOfMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
