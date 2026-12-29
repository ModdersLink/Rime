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
	/// DirectorCamera, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IDirectorCamera :
		IAsset
	{
		/// <remarks>
		/// CameraPosition: 'DirectorCameraPosition' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Constrain: { Min: { x: 0.0, y: 0.0, z: 0.0 }, Max: { x: 0.0, y: 0.0, z: 0.0 }, UseMax: false, UseMin: false }, Position: { x: 0.0, y: 0.0, z: 0.0 }, MaxVelocity: 0.0, ConstrainEaseIn: 0.0, ConstrainEaseOut: 0.0, EaseOut: 0.0, EaseIn: 0.0, ConstrainMaxVelocity: 0.0, ProportionalGain: 0.0, UseTarget: false, UseCameraTargetGain: false, UsePrevPosition: false, LockPosition: false, UsePrevVelocity: false, OffsetMotion: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IDirectorCameraPosition CameraPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPosition: 'DirectorCameraPosition' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Constrain: { Min: { x: 0.0, y: 0.0, z: 0.0 }, Max: { x: 0.0, y: 0.0, z: 0.0 }, UseMax: false, UseMin: false }, Position: { x: 0.0, y: 0.0, z: 0.0 }, MaxVelocity: 0.0, ConstrainEaseIn: 0.0, ConstrainEaseOut: 0.0, EaseOut: 0.0, EaseIn: 0.0, ConstrainMaxVelocity: 0.0, ProportionalGain: 0.0, UseTarget: false, UseCameraTargetGain: false, UsePrevPosition: false, LockPosition: false, UsePrevVelocity: false, OffsetMotion: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IDirectorCameraPosition TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animation: 'DirectorCameraAnimation' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Exposure: null, CamPosX: null, FocusPosZ: null, FOV: null, Pan: null, FStop: null, AutoFrameVert: null, FocusPosX: null, CamPosZ: null, Dutch: null, Tilt: null, Metadata: null, CamPosY: null, ExposureBias: null, FocalDistance: null, AutoFrameHoriz: null, FocusPosY: null, Length: 0.0, FocalDistType: 0, AnimType: -1, NumLoops: 0, UseFollowOrient: false, FocusHeading: false, AllowFlipTargetX: false, UseFocusOrient: false, Loop: false, AllowFlipZ: false, FollowHeading: false, AllowFlipTargetY: false, AllowFlipX: false, AllowFlipY: false, AllowFlipTargetZ: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IDirectorCameraAnimation Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Metadata: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string Metadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'DirectorCameraRotation' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Tilt: { MaxVelocity: 0.0, Value: 0.0, Min: 0.0, Max: 0.0 }, Dutch: { MaxVelocity: 0.0, Value: 0.0, Min: 0.0, Max: 0.0 }, Pan: { MaxVelocity: 0.0, Value: 0.0, Min: 0.0, Max: 0.0 }, EaseIn: 0.0, EaseOut: 0.0, UsePrev: false, OffsetMotion: false, Constrain: false, Lock: false, UsePrevVelocity: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IDirectorCameraRotation Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoom: 'DirectorCameraZoom' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { EaseIn: 0.0, FOV: 0.0, Max: 0.0, FrameHeight: 0.0, LensAperture: 0.0, FocalDistance: 0.0, Min: 0.0, EaseOut: 0.0, MaxVelocity: 0.0, Constrain: false, OffsetMotion: false, UseFrameHeight: false, UsePrev: false, Lock: false, UsePrevVelocity: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IDirectorCameraZoom Zoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoFrame: 'DirectorCameraAutoFrame' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { Horizontal: 0.0, EaseIn: 0.0, Vertical: 0.0, MaxVelocity: 0.0, EaseOut: 0.0, UsePrev: false, OffsetMotion: false, AllowFlipVertical: false, Enable: false, Lock: false, AllowFlipHorizontal: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IDirectorCameraAutoFrame AutoFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearClip: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float NearClip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarClip: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float FarClip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDOF: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool EnableDOF
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFarClip: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseFarClip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNearClip: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseNearClip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
