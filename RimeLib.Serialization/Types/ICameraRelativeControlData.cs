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
	/// CameraRelativeControlData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICameraRelativeControlData :
		IDataContainer
	{
		/// <summary>
		/// The type of CameraRelativeControlData.ThrottleOutput, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union ThrottleOutputUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.YawOutput, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union YawOutputUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.ForcedMovingBodyWorldSpaceLock, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union ForcedMovingBodyWorldSpaceLockUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.CameraRelativeControl_Strafe, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union CameraRelativeControl_StrafeUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.CameraRelativeControl_Back, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union CameraRelativeControl_BackUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.PitchOutput, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		public union PitchOutputUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.CameraRelativeControl_Forward, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union CameraRelativeControl_ForwardUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.BrakeOutput, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union BrakeOutputUnion(EntryInputAction, int);

		/// <summary>
		/// The type of CameraRelativeControlData.ForceAlignYawInputHint, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ForceAlignYawInputHintUnion(int, EntryInputAction);

		/// <summary>
		/// The type of CameraRelativeControlData.ForceAlignPitchInputHint, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ForceAlignPitchInputHintUnion(int, EntryInputAction);

		/// <summary>
		/// The type of CameraRelativeControlData.currentGear, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union currentGearUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <remarks>
		/// SpeedRelativeData: 'CameraRelativeControlPerSpeedData[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ICameraRelativeControlPerSpeedData> SpeedRelativeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleOutput: 'EntryInputAction' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -442021152 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ThrottleOutputUnion ThrottleOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchTargetThreshold: 'Float32' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Genesis, Madden25, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 0.1 in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float ForceAlignPitchTargetThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRelativeControl: 'CameraRelativeControlEnum' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CameraRelativeControlEnum CameraRelativeControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawOutput: 'EntryInputAction' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1921408025 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		YawOutputUnion YawOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawTargetThreshold: 'Float32' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Genesis, Madden25, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 0.1 in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float ForceAlignYawTargetThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedMovingBodyWorldSpaceLock: 'EntryInputAction' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 1018573301 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ForcedMovingBodyWorldSpaceLockUnion ForcedMovingBodyWorldSpaceLock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRelativeControl_Strafe: 'EntryInputAction' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1921408025 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CameraRelativeControl_StrafeUnion CameraRelativeControl_Strafe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRelativeControl_Back: 'EntryInputAction' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -765325833 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CameraRelativeControl_BackUnion CameraRelativeControl_Back
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchOutput: 'EntryInputAction' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -754024050 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		PitchOutputUnion PitchOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRelativeControl_Forward: 'EntryInputAction' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -442021152 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CameraRelativeControl_ForwardUnion CameraRelativeControl_Forward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakeOutput: 'EntryInputAction' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -765325833 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BrakeOutputUnion BrakeOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineWithNonRelativeControls: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CombineWithNonRelativeControls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchWithCamera: 'Boolean' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ForceAlignPitchWithCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCameraComponentTransform: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, false in Kingston.<br/>
		/// </remarks>
		bool UseCameraComponentTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertedYawInReverse: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool InvertedYawInReverse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleRelativeForward: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool VehicleRelativeForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawWithCamera: 'Boolean' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ForceAlignYawWithCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleRelativeStrafe: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool VehicleRelativeStrafe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawInputHint: 'Int32' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: -1921408025 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ForceAlignYawInputHintUnion ForceAlignYawInputHint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawInputThreshold: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignYawInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawNoInputThreshold: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignYawNoInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawThresholdPow: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignYawThresholdPow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignYawAngleOffset: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignYawAngleOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchInputHint: 'Int32' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: -754024050 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ForceAlignPitchInputHintUnion ForceAlignPitchInputHint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchInputThreshold: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignPitchInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchNoInputThreshold: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignPitchNoInputThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchThresholdPow: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignPitchThresholdPow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAlignPitchAngleOffset: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ForceAlignPitchAngleOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearFacingCamera: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool RearFacingCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RespectSquareInputMappings: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool RespectSquareInputMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0fc5b2c8: 'EntryInputAction' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1921408025 in Dingo.<br/>
		/// </remarks>
		EntryInputAction _field_0x0fc5b2c8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb7ffa509: 'EntryInputAction' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1921408025 in Dingo.<br/>
		/// </remarks>
		EntryInputAction _field_0xb7ffa509
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe9538401: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.1 in Dingo.<br/>
		/// </remarks>
		float _field_0xe9538401
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x65a8d681: 'EntryInputAction' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -442021152 in Dingo.<br/>
		/// </remarks>
		EntryInputAction _field_0x65a8d681
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4dc56fba: 'EntryInputAction' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -765325833 in Dingo.<br/>
		/// </remarks>
		EntryInputAction _field_0x4dc56fba
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x462f9a98: 'EntryInputAction' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -765325833 in Dingo.<br/>
		/// </remarks>
		EntryInputAction _field_0x462f9a98
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe65b5b93: 'EntryInputAction' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -442021152 in Dingo.<br/>
		/// </remarks>
		EntryInputAction _field_0xe65b5b93
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa725c2ff: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.1 in Dingo.<br/>
		/// </remarks>
		float _field_0xa725c2ff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf4af4671: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xf4af4671
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7f12aba6: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x7f12aba6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa157d05d: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa157d05d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6efa7467: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x6efa7467
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4d3f20d2: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x4d3f20d2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f09d62b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x3f09d62b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x49947211: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x49947211
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// currentGear: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		currentGearUnion currentGear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
