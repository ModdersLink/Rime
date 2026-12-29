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
	/// StepAssetAnt, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IStepAssetAnt :
		IAntAsset
	{
		/// <remarks>
		/// AssetImpl: 'StepAssetImpl' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { StepAnim: null, NextStepAsset: null, CurrentStepID: { Id: 0 }, AnimStartT: { T: 0 }, AirborneT: { T: 0 }, EndT: { T: 0 }, InterruptableT: null, PlantT: null, DeltaSpeed: { Speed: 0 }, DeltaSpeedMax: { Speed: 0 }, DeltaSpeedMin: { Speed: 0 }, DeltaTurn: { Angle: 0 }, DeltaTurnMax: { Angle: 0 }, DeltaTurnMin: { Angle: 0 }, StartSpeed: { Speed: 0 }, StartPhase: { Phase: 0 }, DeltaPhase: { Phase: 0 }, RunCurveRunStyle: { RunStyle: 0 }, StopStyle: { StartAndEnd: 0 }, StartShoulderAngle: { Angle: 0 }, EndShoulderAngle: { Angle: 0 }, StartLeanAngle: null, EndLeanAngle: null, AirbornePosition: { X: 0, Z: 0 } } in Morrison.<br/>
		/// </remarks>
		IStepAssetImpl AssetImpl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
