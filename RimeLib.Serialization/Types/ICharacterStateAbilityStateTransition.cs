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
	/// CharacterStateAbilityStateTransition, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateAbilityStateTransition
	{
		/// <remarks>
		/// RequiredChannelValues: 'CharacterStateRequiredChannelValueData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateRequiredChannelValueData?> RequiredChannelValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetChannelValue: 'CharacterStateChannelValueData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateChannelValueData?> SetChannelValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromAbilityState: 'PlayerAbilityState' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 7 in Walrus.<br/>
		/// </remarks>
		PlayerAbilityState FromAbilityState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToAbilityState: 'PlayerAbilityState' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 7 in Walrus.<br/>
		/// </remarks>
		PlayerAbilityState ToAbilityState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateChangeTimeout: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.3 in Walrus.<br/>
		/// </remarks>
		float StateChangeTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
