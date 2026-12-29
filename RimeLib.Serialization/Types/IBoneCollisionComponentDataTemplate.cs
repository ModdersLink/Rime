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
	/// BoneCollisionComponentDataTemplate, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBoneCollisionComponentDataTemplate :
		ITemplate
	{
		/// <remarks>
		/// SkeletonCollisionData: 'SkeletonCollisionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISkeletonCollisionData? SkeletonCollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasSkeletonCollisionData: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasSkeletonCollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
