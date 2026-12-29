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
	/// GolfBallGrassCollisionComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfBallGrassCollisionComponentData :
		IGrassCollisionComponentData
	{
		/// <remarks>
		/// GolfBallRenderParameters: 'GolfBallGrassColliderRenderParameters' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { MinTrailingStrength: 0.125, NumTrailingOccluders: 8, UseBallGrassControls: false } in Talladega.<br/>
		/// </remarks>
		IGolfBallGrassColliderRenderParameters GolfBallRenderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
