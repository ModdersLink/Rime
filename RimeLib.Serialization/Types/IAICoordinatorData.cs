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
	/// AICoordinatorData, declared in PVZGW3, Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3, Pamplona.<br/>
	/// </remarks>
	public interface IAICoordinatorData :
		IEntityData
	{
		/// <remarks>
		/// PoofEffectData: 'PoofEffectData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPoofEffectData> PoofEffectData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TokenSettings: 'TokenDataSetting[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<ITokenDataSetting?> TokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIsToUpdatePerTick: 'UInt32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		uint AIsToUpdatePerTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DifficultySetting: 'AIDifficultySetting' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 3 in Pamplona.<br/>
		/// </remarks>
		AIDifficultySetting DifficultySetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
