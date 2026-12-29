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
	/// RaceVehicleDamageModelStrengthToughnessData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IRaceVehicleDamageModelStrengthToughnessData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PlayerVehicleData: 'StrengthToughnessData' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Strength: 50.0, Toughness: 50.0 } in Excalibur.<br/>
		/// </remarks>
		IStrengthToughnessData PlayerVehicleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiVehicleData: 'StrengthToughnessData' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Strength: 50.0, Toughness: 50.0 } in Excalibur.<br/>
		/// </remarks>
		IStrengthToughnessData AiVehicleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCopVehicleData: 'MaxStrengthData' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { MaxStrength: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IMaxStrengthData PlayerCopVehicleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
