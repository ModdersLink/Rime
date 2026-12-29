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
	/// BWCSMAction_SpawnEntity, declared in Beyond, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SpawnEntity :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_SpawnEntity.OrientationOffset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Beyond, Morrison.<br/>
		/// float: 'Float32' from DAI.<br/>
		/// </remarks>
		public union OrientationOffsetUnion(IVec3, float);

		/// <remarks>
		/// ReleaseSocket: 'SocketId' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { NameAsset: null, SelectedSocket: 0 } in Morrison.<br/>
		/// </remarks>
		ISocketId ReleaseSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectBlueprint: 'ObjectBlueprint' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IObjectBlueprint? ObjectBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationOffset: 'Vec3' in Beyond, Morrison, 'Float32' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Morrison, 0.0 in DAI.<br/>
		/// </remarks>
		OrientationOffsetUnion OrientationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOffset: 'Vec3' in Beyond, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IVec3 SpawnOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReleaseFromSocket: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool ReleaseFromSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCameraOrientation: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool UseCameraOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'Blueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionReference: 'SpawnEntityReference' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		SpawnEntityReference PositionReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachPoint: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int AttachPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationReference: 'SpawnEntityReference' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		SpawnEntityReference OrientationReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnLocation: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? SpawnLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnEventEntity: 'BWCSMActionTarget' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		BWCSMActionTarget SpawnEventEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyOnEnd: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool DestroyOnEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
