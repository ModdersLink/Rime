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
	/// HolsterSlotAntBinding, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHolsterSlotAntBinding :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// HolsterSlotEnum: 'AntEnumeration' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAntEnumeration? HolsterSlotEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneId: 'SocketId' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { SelectedSocket: 0 } in Contact.<br/>
		/// </remarks>
		ISocketId BoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
