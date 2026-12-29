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
	/// AutoAimData, declared in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Contact, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, ValueType in NFS12, Venice.<br/>
	/// </remarks>
	public interface IAutoAimData
	{
		/// <summary>
		/// The type of AutoAimData.PoseType, which differs between games.
		/// </summary>
		/// <remarks>
		/// CharacterPoseType: 'CharacterPoseType' from Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// FBCharacterPoseType: 'FBCharacterPoseType' from Kingston.<br/>
		/// </remarks>
		public union PoseTypeUnion(CharacterPoseType, FBCharacterPoseType);

		/// <remarks>
		/// AutoAimOuterBoxOffset: 'Vec3' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 1.2, z: 0.0 } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.0, Y: 1.2, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 AutoAimOuterBoxOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAimOuterBoxExtends: 'Vec3' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.75, y: 1.0, z: 0.75 } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.75, Y: 1.0, Z: 0.75 } in Kingston.<br/>
		/// </remarks>
		IVec3 AutoAimOuterBoxExtends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAimInnerBoxOffset: 'Vec3' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 1.2, z: 0.0 } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.0, Y: 1.2, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 AutoAimInnerBoxOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAimInnerBoxExtends: 'Vec3' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.25, y: 0.25, z: 0.25 } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.25, Y: 0.25, Z: 0.25 } in Kingston.<br/>
		/// </remarks>
		IVec3 AutoAimInnerBoxExtends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseType: 'CharacterPoseType' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'FBCharacterPoseType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 2020994791 in Kingston.<br/>
		/// </remarks>
		PoseTypeUnion PoseType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
