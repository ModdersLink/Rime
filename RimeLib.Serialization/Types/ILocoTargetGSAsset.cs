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
	/// LocoTargetGSAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ILocoTargetGSAsset :
		ITableValueAsset
	{
		/// <remarks>
		/// Default: 'LocoTargetGS' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TargetPosition: { x: -44444.0, y: -44444.0, z: -44444.0 }, TargetSpeed: -44.0, TargetCadence: -44.0, TargetShoulderAngle: -44.0, CruiseSpeed: -44.0, SnapSpeed: -44.0, MinSpeedForRunStyleTransition: -44.0, MinCruiseSpeedForTurn: -44.0, StartPhase: 0.0, EmotionIntensity: 0.0, EmotionHappiness: 0.0, PreferredTurnDirection: 3, IsValid: false } in FC25, FC26.<br/>
		/// </remarks>
		ILocoTargetGS Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
