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
	/// FootballOnScreenTackleFeedbackDisplayData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballOnScreenTackleFeedbackDisplayData
	{
		/// <summary>
		/// The type of FootballOnScreenTackleFeedbackDisplayData.TimingOutcome, which differs between games.
		/// </summary>
		/// <remarks>
		/// TackleTimingOutcomeEnum: 'TackleTimingOutcomeEnum' from Madden25.<br/>
		/// TackleOnScreenIndicatorTimingOutcomeEnum: 'TackleOnScreenIndicatorTimingOutcomeEnum' from Madden26.<br/>
		/// </remarks>
		public union TimingOutcomeUnion(TackleTimingOutcomeEnum, TackleOnScreenIndicatorTimingOutcomeEnum);

		/// <summary>
		/// The type of FootballOnScreenTackleFeedbackDisplayData.AimingOutcome, which differs between games.
		/// </summary>
		/// <remarks>
		/// TackleAimingOutcomeEnum: 'TackleAimingOutcomeEnum' from Madden25.<br/>
		/// TackleOnScreenIndicatorAimingOutcomeEnum: 'TackleOnScreenIndicatorAimingOutcomeEnum' from Madden26.<br/>
		/// </remarks>
		public union AimingOutcomeUnion(TackleAimingOutcomeEnum, TackleOnScreenIndicatorAimingOutcomeEnum);

		/// <remarks>
		/// TimingOutcome: 'TackleTimingOutcomeEnum' in Madden25, 'TackleOnScreenIndicatorTimingOutcomeEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		TimingOutcomeUnion TimingOutcome
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleAngle: 'Float32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float TackleAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingOutcome: 'TackleAimingOutcomeEnum' in Madden25, 'TackleOnScreenIndicatorAimingOutcomeEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		AimingOutcomeUnion AimingOutcome
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBrokenTackle: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsBrokenTackle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTackle: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsTackle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldShow: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ShouldShow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacklePosition: 'Vec3' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden26.<br/>
		/// </remarks>
		IVec3 TacklePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleType: 'TackleOnScreenIndicatorTackleTypeEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 8 in Madden26.<br/>
		/// </remarks>
		TackleOnScreenIndicatorTackleTypeEnum TackleType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
