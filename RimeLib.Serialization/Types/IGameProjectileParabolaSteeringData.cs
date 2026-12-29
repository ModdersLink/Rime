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
	/// GameProjectileParabolaSteeringData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IGameProjectileParabolaSteeringData :
		IGameProjectileVelocityMoverModifierData
	{
		/// <remarks>
		/// Parabola: 'GameProjectileParabola' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { MaxRange: 10.0, MaxHeight: 2.0 } in DAI.<br/>
		/// </remarks>
		IGameProjectileParabola Parabola
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
