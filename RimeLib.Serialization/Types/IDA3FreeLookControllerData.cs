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
	/// DA3FreeLookControllerData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IDA3FreeLookControllerData :
		IDA3CinebotControllerData
	{
		/// <remarks>
		/// TopTransposer: 'CinebotTransposerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotTransposerData? TopTransposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterTransposer: 'CinebotTransposerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotTransposerData? CenterTransposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BottomTransposer: 'CinebotTransposerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotTransposerData? BottomTransposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopComposer: 'CinebotComposerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotComposerData? TopComposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterComposer: 'CinebotComposerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotComposerData? CenterComposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BottomComposer: 'CinebotComposerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotComposerData? BottomComposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplineTension: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.8 in DAI.<br/>
		/// </remarks>
		float SplineTension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchInterpolationControls: 'DA3FreeLookLerpData' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { InputControl: -754024050, DeadZone: 0.2, FallOff: 0.1, RecenterFallOff: 0.1, CenterPosition: 0.5, Acceleration: 0.25, Deceleration: 0.25, MaxSpeed: 0.03, OverrideCenterPosition: false } in DAI.<br/>
		/// </remarks>
		IDA3FreeLookLerpData PitchInterpolationControls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadingControls: 'DA3FreeLookHeadingData' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { InputControl: -1921408025, DeadZone: 0.1, Acceleration: 30.0, Deceleration: 45.0, MaxSpeed: 5.0, DeltaSlop: 12.5, DeltaSlopTime: 0.5, AnchorRelative: false } in DAI.<br/>
		/// </remarks>
		IDA3FreeLookHeadingData HeadingControls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
