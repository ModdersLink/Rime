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
	/// EACharacterPhysicsComponentData, declared in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IEACharacterPhysicsComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: { Packed: 0 } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsBlueprint: 'ObjectBlueprint' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IObjectBlueprint? PhysicsBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsEntity: 'PhysicsEntityData' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IPhysicsEntityData? PhysicsEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneMaterials: 'MaterialDecl[]' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IMaterialDecl> BoneMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseServerRagdoll: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool UseServerRagdoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAuthoritative: 'Boolean' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool ClientAuthoritative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectsWorldOnly: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool EffectsWorldOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoCreate: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AutoCreate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
