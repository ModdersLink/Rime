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
	/// StarshipMovementComponentData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipMovementComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// StarshipMovementConfig: 'StarshipMovementConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementConfig? StarshipMovementConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialThrottleRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.625 in Incom.<br/>
		/// </remarks>
		float InitialThrottleRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
