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
	/// PhantomEntityData, declared in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPhantomEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionOffset: 'Vec3' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 PositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoxSize: 'Vec3' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 2.0, y: 2.0, z: 2.0 } in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 BoxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhantomTransform: 'LinearTransform' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform PhantomTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncQueryPointerAsset: 'AntRef' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Tunguska, Walrus, Whiteshark, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntRef AsyncQueryPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePhantom: 'Boolean' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnablePhantom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeVehicles: 'Boolean' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IncludeVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeCharacters: 'Boolean' in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Incom, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IncludeCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeActors: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool IncludeActors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialOffsets: 'MaterialOffset[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IMaterialOffset> MaterialOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetTransformFromAnimatable: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool GetTransformFromAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
