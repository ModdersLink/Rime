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
	/// GrassCollisionComponentData, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassCollisionComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// RenderParameters: 'GrassColliderRenderParameters' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Default: { EllipsoidRadius: 0.1, MaxMotionContribution: 0.75, Strength: 0.1, Shape: 0, DistanceAttenuation: 10.0, RootRelStrength: 50.0 } in Beyond, FC26, Madden25, Talladega, { EllipsoidRadius: 0.0, MaxMotionContribution: 0.0, Strength: 0.0, Shape: 0, DistanceAttenuation: 0.0, RootRelStrength: 0.0 } in FC25.<br/>
		/// </remarks>
		IGrassColliderRenderParameters RenderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
