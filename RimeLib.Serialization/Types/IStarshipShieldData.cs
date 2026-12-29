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
	/// StarshipShieldData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipShieldData :
		IStarshipBaseConfig
	{
		/// <remarks>
		/// InitialShieldHealth: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? InitialShieldHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShieldHealth: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MaxShieldHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondLayerShieldPercentThreshold: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? SecondLayerShieldPercentThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperChargedShieldRegenLevel: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? SuperChargedShieldRegenLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoseSuperChargeDecayRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? LoseSuperChargeDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShieldRegenRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MaxShieldRegenRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinShieldRegenRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MinShieldRegenRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRegenLevelRegenDelay: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MaxRegenLevelRegenDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRegenLevelRegenDelay: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MinRegenLevelRegenDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenByPowerLevel: 'StarshipShieldRegenByPowerLevel[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipShieldRegenByPowerLevel> ShieldRegenByPowerLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenRateFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? ShieldRegenRateFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenDelayFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? ShieldRegenDelayFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenRateFactorCurve: 'StarshipDataCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipDataCurve? ShieldRegenRateFactorCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBulletHitAngleThreshold: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 45.0 in Incom.<br/>
		/// </remarks>
		float UseBulletHitAngleThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldMaterial: 'MaterialDecl' in Incom.<br/>
		/// Flags: Blittable in Incom.<br/>
		/// Default: { Packed: 0 } in Incom.<br/>
		/// </remarks>
		IMaterialDecl ShieldMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
