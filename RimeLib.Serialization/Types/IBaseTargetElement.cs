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
	/// BaseTargetElement, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBaseTargetElement :
		IDataContainer
	{
		/// <summary>
		/// The type of BaseTargetElement.BoneId, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISocketId: 'SocketId' from Contact.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union BoneIdUnion(ISocketId, int);

		/// <remarks>
		/// BoneId: 'SocketId' in Contact, 'Int32' in DAI.<br/>
		/// Flags: Blittable in Contact, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: { SelectedSocket: 0 } in Contact, 533266853 in DAI.<br/>
		/// </remarks>
		BoneIdUnion BoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.5 in Contact, DAI.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationOffset: 'Vec3' in Contact, DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI.<br/>
		/// </remarks>
		IVec3 RotationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOffset: 'Vec3' in Contact, DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI.<br/>
		/// </remarks>
		IVec3 PositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetNameReference: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference TargetNameReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetIndex: 'Int32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int TargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDisabled: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool StartDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartCombatDisabled: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool StartCombatDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalTarget: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool GlobalTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
