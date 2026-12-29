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
	/// AiSearchManagerEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IAiSearchManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// SpeedLimit: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 20.0 in Roboto.<br/>
		/// </remarks>
		float SpeedLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastKnownLocation: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Roboto.<br/>
		/// </remarks>
		ILinearTransform LastKnownLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextId: 'AiContextId' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IAiContextId? ContextId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchRadius: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 400.0 in Roboto.<br/>
		/// </remarks>
		float SearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
