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
	/// CharacterHeadEyeItem, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICharacterHeadEyeItem :
		ICharacterMorphHeadRecipeItem
	{
		/// <remarks>
		/// EyeColor: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		IVec3 EyeColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegacyEyeColor: 'MorphHeadEyeColor_DBE' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		MorphHeadEyeColor_DBE LegacyEyeColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegacyEnumValue: 'MorphHeadEyeShape_DBE' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// </remarks>
		MorphHeadEyeShape_DBE LegacyEnumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
