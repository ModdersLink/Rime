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
	/// AvatarBodyMetaDef, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAvatarBodyMetaDef :
		IMarketplaceItemData
	{
		/// <summary>
		/// The type of AvatarBodyMetaDef.DefaultBodyType, which differs between games.
		/// </summary>
		/// <remarks>
		/// AvatarBodyType: 'AvatarBodyType' from Madden25.<br/>
		/// CharacterBodyType_DBE: 'CharacterBodyType_DBE' from Madden26.<br/>
		/// </remarks>
		public union DefaultBodyTypeUnion(AvatarBodyType, CharacterBodyType_DBE);

		/// <remarks>
		/// AvatarBodyArchetypes: 'AvatarBodyArchetype[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAvatarBodyArchetype> AvatarBodyArchetypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeight: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		int DefaultHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultWeight: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		int DefaultWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gender: 'Gender_DBE' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// </remarks>
		Gender_DBE Gender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBodyType: 'AvatarBodyType' in Madden25, 'CharacterBodyType_DBE' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		DefaultBodyTypeUnion DefaultBodyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
