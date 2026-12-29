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
	/// BoolProvider_CharacterPhysicsState, declared in Contact, DAI, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBoolProvider_CharacterPhysicsState :
		IBoolProvider
	{
		/// <remarks>
		/// Character: 'EntityProvider' in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IEntityProvider? Character
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'CharacterStateType' in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		CharacterStateType State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
