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
	/// SocketInfo, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison, ValueType in DAI.<br/>
	/// </remarks>
	public interface ISocketInfo :
		ISocketBase
	{
		/// <remarks>
		/// SocketNameAssetGUID: 'CString' in Beyond, Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: "" in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		string SocketNameAssetGUID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformOffset: 'LinearTransform' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ILinearTransform TransformOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneName: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string BoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredAlignOnBoneOverrideName: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string MirroredAlignOnBoneOverrideName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredBoneName: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string MirroredBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignOnBoneOverrideName: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string AlignOnBoneOverrideName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSocketName: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: "&lt;Unnamed&gt;" in Beyond, "" in Morrison.<br/>
		/// </remarks>
		string DebugSocketName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredAlignOnBoneOverrideNameHash: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int MirroredAlignOnBoneOverrideNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignOnBoneRatio: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float AlignOnBoneRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignOnBoneOverrideNameHash: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int AlignOnBoneOverrideNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredBoneNameHash: 'Int32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		int MirroredBoneNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneNameHash: 'Int32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		int BoneNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocketHash: 'Int32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		int SocketHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignOnBoneOverride: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AlignOnBoneOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyANTRotationCompensation: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ApplyANTRotationCompensation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneId: 'SocketBoneId' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Hash: 0 } in DAI.<br/>
		/// </remarks>
		ISocketBoneId BoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
