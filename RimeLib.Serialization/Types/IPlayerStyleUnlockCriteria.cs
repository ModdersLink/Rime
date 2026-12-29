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
	/// PlayerStyleUnlockCriteria, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPlayerStyleUnlockCriteria
	{
		/// <summary>
		/// The type of PlayerStyleUnlockCriteria.BodyType, which differs between games.
		/// </summary>
		/// <remarks>
		/// AvatarBodyType: 'AvatarBodyType' from Madden25.<br/>
		/// CharacterBodyType_DBE: 'CharacterBodyType_DBE' from Madden26.<br/>
		/// </remarks>
		public union BodyTypeUnion(AvatarBodyType, CharacterBodyType_DBE);

		/// <remarks>
		/// Ratings: 'Rating[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IRating> Ratings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquippedAbilities: 'Ability[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAbility?> EquippedAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyType: 'AvatarBodyType' in Madden25, 'CharacterBodyType_DBE' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		BodyTypeUnion BodyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBodyType: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseBodyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
