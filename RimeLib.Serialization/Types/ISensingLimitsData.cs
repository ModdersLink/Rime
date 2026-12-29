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
	/// SensingLimitsData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact.<br/>
	/// </remarks>
	public interface ISensingLimitsData
	{
		/// <remarks>
		/// MaxVolume: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 150.0 in Contact.<br/>
		/// </remarks>
		float MaxVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSize: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 20.0 in Contact.<br/>
		/// </remarks>
		float MaxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 10.0 in Contact.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleLimits: 'SensingLimits' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 } in Contact.<br/>
		/// </remarks>
		ISensingLimits IdleLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackLimits: 'SensingLimits' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 } in Contact.<br/>
		/// </remarks>
		ISensingLimits FallbackLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatLimits: 'SensingLimits' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 } in Contact.<br/>
		/// </remarks>
		ISensingLimits CombatLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BerserkLimits: 'SensingLimits' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 } in Contact.<br/>
		/// </remarks>
		ISensingLimits BerserkLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlertLimits: 'SensingLimits' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 } in Contact.<br/>
		/// </remarks>
		ISensingLimits AlertLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
