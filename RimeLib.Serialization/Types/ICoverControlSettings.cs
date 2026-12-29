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
	/// CoverControlSettings, declared in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICoverControlSettings :
		IDataContainer
	{
		/// <remarks>
		/// FiringTimes: 'Float32[]' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> FiringTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleTimes: 'Float32[]' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> IdleTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionThreshold: 'Float32' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.25 in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressionThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeCoverWhenDamagedTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3.0 in Havana.<br/>
		/// </remarks>
		float TakeCoverWhenDamagedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSuppression: 'Boolean' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowSuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverHoverSettings: 'CoverHoverData' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { CoverSideHoverSettings: { ShotAtStepChance: 0, AimAtStepChance: 25, AimAtStepInterval: 0.5, IdleStepChance: 25, IdleStepInterval: 4.0, SideStepInitialCooldown: 1.0, SideStepCooldown: 3.0, SideStepAngleThreshold: 20 }, MaxDistanceToTarget: 40.0, MinHoverTime: 0.0, MaxHoverTime: 0.0, MinHoverInterval: 0.0, MaxHoverInterval: 0.0 } in Incom, Walrus, { MaxDistanceToTarget: 40.0, MinHoverTime: 0.0, MaxHoverTime: 0.0, MinHoverInterval: 0.0, MaxHoverInterval: 0.0, CoverSideHoverSettings: { ShotAtStepChance: 0, AimAtStepChance: 25, AimAtStepInterval: 0.5, IdleStepChance: 25, IdleStepInterval: 4.0, SideStepInitialCooldown: 1.0, SideStepCooldown: 3.0, SideStepAngleThreshold: 20 } } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		ICoverHoverData CoverHoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverSideStepSettings: 'CoverSideStepData' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { ShotAtStepChance: 0, AimAtStepChance: 25, AimAtStepInterval: 0.5, IdleStepChance: 25, IdleStepInterval: 4.0, SideStepInitialCooldown: 1.0, SideStepCooldown: 3.0, SideStepAngleThreshold: 20 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ICoverSideStepData? CoverSideStepSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowOpenCoverCrouch: 'Boolean' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AllowOpenCoverCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
