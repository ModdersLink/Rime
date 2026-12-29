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
	/// CSMDebugDrawableCone, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface ICSMDebugDrawableCone :
		ICSMDebugDrawable
	{
		/// <remarks>
		/// Color: 'Vec4' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IVec4 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartPointProvider: 'Vector3Provider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IVector3Provider? StartPointProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndPointProvider: 'Vector3Provider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IVector3Provider? EndPointProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadiusProvider: 'FloatProvider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IFloatProvider? RadiusProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.5 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
