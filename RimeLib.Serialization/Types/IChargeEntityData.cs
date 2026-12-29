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
	/// ChargeEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IChargeEntityData :
		IChargeEntityBaseData
	{
		/// <remarks>
		/// ChargeGameStateBinding: 'ChargeBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { ChargePrepared: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ChargeActivated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ChargeImpact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IChargeBinding ChargeGameStateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackRange: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float FallbackRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackDamage: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 50.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float FallbackDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightDifference: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float HeightDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuccessStateTime: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float SuccessStateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceToStandOnCharge: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ForceToStandOnCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
