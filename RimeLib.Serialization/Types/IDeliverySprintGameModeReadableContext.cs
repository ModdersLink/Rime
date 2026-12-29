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
	/// DeliverySprintGameModeReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeReadableContext.GameModeType: 10 in Excalibur.<br/>
	/// </remarks>
	public interface IDeliverySprintGameModeReadableContext :
		ISprintGameModeReadableContext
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
		/// Rival: 'RivalDefinition' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalDefinition? Rival
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
