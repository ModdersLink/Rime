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
	/// WeaponRegularSocketObjectData, declared in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponRegularSocketObjectData :
		IWeaponSocketObjectData
	{
		/// <summary>
		/// The type of WeaponRegularSocketObjectData.Mesh3pTransforms, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ILinearTransform&gt;: 'LinearTransform[]' from Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IList&lt;ISparseTransformArray&gt;: 'SparseTransformArray[]' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union Mesh3pTransformsUnion(IList<ILinearTransform>, IList<ISparseTransformArray>);

		/// <remarks>
		/// Mesh3pTransforms: 'LinearTransform[]' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark, 'SparseTransformArray[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Mesh3pTransformsUnion Mesh3pTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
