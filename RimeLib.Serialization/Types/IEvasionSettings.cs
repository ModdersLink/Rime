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
	/// EvasionSettings, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Havana.<br/>
	/// </remarks>
	public interface IEvasionSettings
	{
		/// <remarks>
		/// EvasionValidTimeAfterShot: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3.0 in Havana.<br/>
		/// </remarks>
		float EvasionValidTimeAfterShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCoverRemanTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float MinCoverRemanTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoverRemanTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float MaxCoverRemanTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrowEvasionAngle: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 5.0 in Havana.<br/>
		/// </remarks>
		float NarrowEvasionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DodgeSettings: 'DodgeEvasionSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MaxDodgeReactTime: 0.0, MinDodgeRemainInCrouchTime: 3.0, MaxDodgeRemainInCrouchTime: 6.0, DodgeTypeBookingValidTime: 3.0, DodgeTypeBookingBlockingCone: 10.0 } in Havana.<br/>
		/// </remarks>
		IDodgeEvasionSettings DodgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrowSideStepAndFireTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings NarrowSideStepAndFireTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrowDodgeTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings NarrowDodgeTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrowTakeCoverTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings NarrowTakeCoverTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCoverDistanceNarrowCone: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float MinCoverDistanceNarrowCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoverDistanceNarrowCone: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10.0 in Havana.<br/>
		/// </remarks>
		float MaxCoverDistanceNarrowCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WideEvasionAngle: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 30.0 in Havana.<br/>
		/// </remarks>
		float WideEvasionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WideSideStepAndFireTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings WideSideStepAndFireTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WideTakeCoverTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings WideTakeCoverTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCoverDistanceWideCone: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float MinCoverDistanceWideCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoverDistanceWideCone: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10.0 in Havana.<br/>
		/// </remarks>
		float MaxCoverDistanceWideCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathReactionDistance: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 8.0 in Havana.<br/>
		/// </remarks>
		float DeathReactionDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathReactionTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2.0 in Havana.<br/>
		/// </remarks>
		float DeathReactionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathReactionTakeCoverTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings DeathReactionTakeCoverTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCoverDistanceDeathReaction: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float MinCoverDistanceDeathReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoverDistanceDeathReaction: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10.0 in Havana.<br/>
		/// </remarks>
		float MaxCoverDistanceDeathReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathReactionSideStepAndFireTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings DeathReactionSideStepAndFireTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathReactionGrenadeTokenSettings: 'EvasionTokenSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IEvasionTokenSettings DeathReactionGrenadeTokenSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
