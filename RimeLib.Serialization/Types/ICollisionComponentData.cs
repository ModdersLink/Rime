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
	/// CollisionComponentData, declared in Beyond, Morrison, Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison, Pamplona.<br/>
	/// </remarks>
	public interface ICollisionComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// CollisionDescriptionList: 'CollisionDescriptionList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ICollisionDescriptionList? CollisionDescriptionList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collisions: 'CollisionDefinitionStruct[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICollisionDefinitionStruct> Collisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsBodies: 'EntityData[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IEntityData?> PhysicsBodies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionLayer: 'RigidBodyCollisionLayer' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1 in Pamplona.<br/>
		/// </remarks>
		RigidBodyCollisionLayer CollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Packed: 0 } in Pamplona.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
