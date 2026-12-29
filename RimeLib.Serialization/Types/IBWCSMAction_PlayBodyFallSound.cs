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
	/// BWCSMAction_PlayBodyFallSound, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_PlayBodyFallSound :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_PlayBodyFallSound.SourceBoneId, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISocketId: 'SocketId' from Contact.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union SourceBoneIdUnion(ISocketId, int);

		/// <remarks>
		/// SourceBoneId: 'SocketId' in Contact, 'Int32' in DAI.<br/>
		/// Flags: Blittable in Contact, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: { SelectedSocket: 0 } in Contact, 0 in DAI.<br/>
		/// </remarks>
		SourceBoneIdUnion SourceBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMaterial: 'MaterialDecl' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { Packed: 0 } in Contact, DAI.<br/>
		/// </remarks>
		IMaterialDecl OverrideMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
