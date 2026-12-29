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
	/// TransformProvider_FindTransformByNavProbe, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITransformProvider_FindTransformByNavProbe :
		ITransformProvider
	{
		/// <remarks>
		/// MinDistance: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideProbeStartPosition: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? OverrideProbeStartPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndClearanceRadius: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? EndClearanceRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'TransformProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITransformProvider? Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndClearanceMode: 'TransformProvider_FindTransformByNavProbe_EndClearanceMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		TransformProvider_FindTransformByNavProbe_EndClearanceMode EndClearanceMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetPhysicsPosition: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool GetPhysicsPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
