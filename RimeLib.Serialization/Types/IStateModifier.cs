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
	/// StateModifier, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IStateModifier :
		IDamageModifierBaseData
	{
		/// <summary>
		/// The type of StateModifier.State, which differs between games.
		/// </summary>
		/// <remarks>
		/// CharacterStateType: 'CharacterStateType' from Casablanca, Tunguska.<br/>
		/// FBCharacterStateType: 'FBCharacterStateType' from Glacier, Kingston.<br/>
		/// </remarks>
		public union StateUnion(CharacterStateType, FBCharacterStateType);

		/// <remarks>
		/// State: 'CharacterStateType' in Casablanca, Tunguska, 'FBCharacterStateType' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Tunguska, -669625396 in Glacier, Kingston.<br/>
		/// </remarks>
		StateUnion State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
