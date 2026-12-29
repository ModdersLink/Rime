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
	/// DefensiveCollisionDefinition, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison, Blittable | ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IDefensiveCollisionDefinition
	{
		/// <summary>
		/// The type of DefensiveCollisionDefinition.BoneId, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISocketId: 'SocketId' from Beyond, Contact, Morrison.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union BoneIdUnion(ISocketId, int);

		/// <remarks>
		/// BoneOffset: 'Vec3' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IVec3 BoneOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneId: 'SocketId' in Beyond, Contact, Morrison, 'Int32' in DAI.<br/>
		/// Flags: none in Beyond, Morrison, Blittable in Contact, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: { NameAsset: null, SelectedSocket: 0 } in Beyond, Morrison, { SelectedSocket: 0 } in Contact, 932584161 in DAI.<br/>
		/// </remarks>
		BoneIdUnion BoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttachmentDepth: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0.5 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float MaxAttachmentDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableLayer: 'UInt32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		uint DisableLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetIndex: 'Int32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		int TargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollidesWithProjectiles: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool CollidesWithProjectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
