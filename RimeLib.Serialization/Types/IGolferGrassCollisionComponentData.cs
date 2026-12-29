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
	/// GolferGrassCollisionComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolferGrassCollisionComponentData :
		IGrassCollisionComponentData
	{
		/// <remarks>
		/// GolferRenderParameters: 'GolferGrassColliderRenderParameters' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { FootControlJoints: null, FootMotionJoint: 0 } in Talladega.<br/>
		/// </remarks>
		IGolferGrassColliderRenderParameters GolferRenderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
