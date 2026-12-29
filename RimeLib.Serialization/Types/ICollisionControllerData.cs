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
	/// CollisionControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICollisionControllerData :
		ILogicControllerData
	{
		/// <remarks>
		/// Collision: 'ExtendedCollisionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IExtendedCollisionData? Collision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionInterpolator: 'ValueInterpolatorData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueInterpolatorData? CompressionInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecompressionDelay: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float DecompressionDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecompressionInterpolator: 'ValueInterpolatorData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueInterpolatorData? DecompressionInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
