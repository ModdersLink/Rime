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
	/// RigidMeshSocketTransform, declared in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRigidMeshSocketTransform
	{
		/// <summary>
		/// The type of RigidMeshSocketTransform.SocketObject, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWeaponRegularSocketObjectData?: 'WeaponRegularSocketObjectData' from Contact, Havana, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SocketObjectUnion(IWeaponRegularSocketObjectData?, IDataContainer?);

		/// <remarks>
		/// Transform: 'LinearTransform' in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, Havana, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocketObject: 'WeaponRegularSocketObjectData' in Contact, Havana, NFS12, PVZGW1, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SocketObjectUnion SocketObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
