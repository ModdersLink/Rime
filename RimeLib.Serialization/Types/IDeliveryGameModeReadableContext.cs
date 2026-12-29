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
	/// DeliveryGameModeReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeReadableContext.GameModeType: 4 in Excalibur.<br/>
	/// </remarks>
	public interface IDeliveryGameModeReadableContext :
		IRaceGameModeReadableContext
	{
		/// <remarks>
		/// DeliveryOutput: 'DeliveryOutput' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { PenaltyBands: null, DistanceToNextObjective: 0.0, VehicleHealth: 0.0, PenaltyForDamage: 0, IsVehicleDelivery: false } in Excalibur.<br/>
		/// </remarks>
		IDeliveryOutput DeliveryOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModeDescription: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string ModeDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLimits: 'Float32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<float> TimeLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalTimeLimit: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float TotalTimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeTrialRanking: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int TimeTrialRanking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextTimeLimit: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float NextTimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTimeAFailState: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsTimeAFailState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimerStarted: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool TimerStarted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
