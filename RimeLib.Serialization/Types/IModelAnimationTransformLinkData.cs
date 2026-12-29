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
	/// ModelAnimationTransformLinkData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// Default of EntityLinkData.LinkName: "ModelAnimationEntity" in Walrus.<br/>
	/// </remarks>
	public interface IModelAnimationTransformLinkData :
		IEntityTransformLinkData
	{
		/// <remarks>
		/// Bone: 'GameplayBones' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: -1 in Walrus.<br/>
		/// </remarks>
		GameplayBones Bone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
