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
	/// PunchComboBehaviorData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPunchComboBehaviorData :
		IGameDataContainer
	{
		/// <remarks>
		/// ComboInputTimeWindow: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ComboInputTimeWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboLevelLimit: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint ComboLevelLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimBehaviorPerComboLevel: 'PunchAnimBehaviorData[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IPunchAnimBehaviorData> AnimBehaviorPerComboLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboLevelLimitWaitTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.4 in PVZGW3.<br/>
		/// </remarks>
		float ComboLevelLimitWaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
