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
	/// ScreenSpaceComposerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IScreenSpaceComposerData :
		ICinebotComposerData
	{
		/// <summary>
		/// The type of ScreenSpaceComposerData.OffsetScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotVec3CurveData?: 'CinebotVec3CurveData' from Contact, DAI.<br/>
		/// IVec3CurveData?: 'Vec3CurveData' from NFS12.<br/>
		/// </remarks>
		public union OffsetScaleUnion(ICinebotVec3CurveData?, IVec3CurveData?);

		/// <remarks>
		/// TargetPart: 'CString' in Contact, DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: "" in Contact, DAI, NFS12.<br/>
		/// </remarks>
		string TargetPart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinebotLocatorIdentifier: 'CinebotLocatorIdentifierAsset' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ICinebotLocatorIdentifierAsset? CinebotLocatorIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetScale: 'CinebotVec3CurveData' in Contact, DAI, 'Vec3CurveData' in NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		OffsetScaleUnion OffsetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Secondary: 'ScreenSpaceComposerTarget' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, TargetPart: "", MaxAngleSoft: 45.0, MaxAngleHard: 90.0, Enabled: false } in Contact, DAI, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, TargetPart: "", MaxAngleHard: 90.0, MaxAngleSoft: 45.0, Enabled: false } in NFS12.<br/>
		/// </remarks>
		IScreenSpaceComposerTarget Secondary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardTop: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.1 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float HardTop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftTop: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.5 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SoftTop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftBottom: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.5 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SoftBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardBottom: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.9 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float HardBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalBlendTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float VerticalBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalBlendControl: 'ScreenSpaceComposerBlendControl' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable in Contact, DAI, none in NFS12.<br/>
		/// Default: { Scale: 1.0, InputThreshold: 0.0, Delay: 0.0, RateIn: 0.0, RateOut: 0.0, Enabled: false } in Contact, DAI, { InputThreshold: 0.0, Scale: 1.0, RateOut: 0.0, Delay: 0.0, RateIn: 0.0, Enabled: false } in NFS12.<br/>
		/// </remarks>
		IScreenSpaceComposerBlendControl VerticalBlendControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardLeft: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.1 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float HardLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftLeft: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.5 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SoftLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftRight: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.5 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SoftRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardRight: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.9 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float HardRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalBlendTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float HorizontalBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalBlendControl: 'ScreenSpaceComposerBlendControl' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable in Contact, DAI, none in NFS12.<br/>
		/// Default: { Scale: 1.0, InputThreshold: 0.0, Delay: 0.0, RateIn: 0.0, RateOut: 0.0, Enabled: false } in Contact, DAI, { InputThreshold: 0.0, Scale: 1.0, RateOut: 0.0, Delay: 0.0, RateIn: 0.0, Enabled: false } in NFS12.<br/>
		/// </remarks>
		IScreenSpaceComposerBlendControl HorizontalBlendControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 45.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roll: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float Roll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearPlane: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: -1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float NearPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarPlane: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: -1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FarPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpDampingBlendTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.2 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float UpDampingBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUpFromScene: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool UseUpFromScene
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUpDamping: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool UseUpDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerType: 'NfsVehicleMarkerType' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		NfsVehicleMarkerType MarkerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
