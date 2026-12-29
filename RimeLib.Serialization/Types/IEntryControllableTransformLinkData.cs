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
	/// EntryControllableTransformLinkData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// Default of EntityLinkData.LinkName: "EntryComponent" in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IEntryControllableTransformLinkData :
		IEntityTransformLinkData
	{
		/// <summary>
		/// The type of EntryControllableTransformLinkData.Bone, which differs between games.
		/// </summary>
		/// <remarks>
		/// GameplayBones: 'GameplayBones' from Casablanca, Incom, Walrus.<br/>
		/// IDiceBoneId?: 'DiceBoneId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union BoneUnion(GameplayBones, IDiceBoneId?);

		/// <remarks>
		/// Bone: 'GameplayBones' in Casablanca, Incom, Walrus, 'DiceBoneId' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, none in Glacier, Kingston.<br/>
		/// Default: -1 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		BoneUnion Bone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
