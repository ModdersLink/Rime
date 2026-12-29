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
	/// BWCollisionDefinition, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCollisionDefinition :
		IDataContainer
	{
		/// <summary>
		/// The type of BWCollisionDefinition.BoneId, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISocketId: 'SocketId' from Contact.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union BoneIdUnion(ISocketId, int);

		/// <remarks>
		/// CollisionId: 'CString' in Contact, DAI.<br/>
		/// Flags: LayoutImmutable in Contact, DAI.<br/>
		/// Default: "" in Contact, DAI.<br/>
		/// </remarks>
		string CollisionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneId: 'SocketId' in Contact, 'Int32' in DAI.<br/>
		/// Flags: Blittable in Contact, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: { SelectedSocket: 0 } in Contact, 932584161 in DAI.<br/>
		/// </remarks>
		BoneIdUnion BoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spheres: 'CollisionSphere[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<ICollisionSphere> Spheres
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { Packed: 0 } in Contact, DAI.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
