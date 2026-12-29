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
	/// CinebotCameraEntityData, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotCameraEntityData :
		ISpatialEntityData,
		ICinebotCameraBaseEntityData
	{
		/// <summary>
		/// The type of CinebotCameraEntityData.Camera, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITargetCameraData?: 'TargetCameraData' from Contact, DAI, NFS12.<br/>
		/// ICinebotCameraData?: 'CinebotCameraData' from Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		public union CameraUnion(ITargetCameraData?, ICinebotCameraData?);

		/// <remarks>
		/// SlaveTransform: 'LinearTransform' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ILinearTransform SlaveTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveAnchorPosition: 'Vec3' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IVec3 SlaveAnchorPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveLookatPosition: 'Vec3' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IVec3 SlaveLookatPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveFocusPosition: 'Vec3' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IVec3 SlaveFocusPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LRVTransform: 'LinearTransform' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact.<br/>
		/// </remarks>
		ILinearTransform LRVTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinebotCameraName: 'CString' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: "" in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		string CinebotCameraName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'Int32' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		int Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Camera: 'TargetCameraData' in Contact, DAI, NFS12, 'CinebotCameraData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		CameraUnion Camera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveFov: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SlaveFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveNearPlane: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SlaveNearPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveFarPlane: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SlaveFarPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlaveTimeScale: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SlaveTimeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreventCreationInGameview: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool PreventCreationInGameview
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCameraTransition: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool EnableCameraTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
