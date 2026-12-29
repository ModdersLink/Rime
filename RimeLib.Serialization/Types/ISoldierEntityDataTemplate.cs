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
	/// SoldierEntityDataTemplate, declared in Contact, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISoldierEntityDataTemplate :
		ITemplate,
		ICharacterEntityDataTemplate
	{
		/// <remarks>
		/// CharacterPhysics: 'CharacterPhysicsData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICharacterPhysicsData? CharacterPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCharacterPhysics: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasCharacterPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
