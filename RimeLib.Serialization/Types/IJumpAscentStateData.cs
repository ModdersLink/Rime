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
	/// JumpAscentStateData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IJumpAscentStateData :
		IBoostedJumpStateData
	{
		/// <remarks>
		/// CollisionState: 'CharacterStateType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 4 in Contact.<br/>
		/// </remarks>
		CharacterStateType CollisionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallState: 'CharacterStateType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 4 in Contact.<br/>
		/// </remarks>
		CharacterStateType FallState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
