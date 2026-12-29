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
	/// AreaEntityData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IAreaEntityData :
		IEntityData
	{
		/// <remarks>
		/// QueryPosition: 'LinearTransform' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		ILinearTransform QueryPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaType: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int AreaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateDistance: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 20.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float UpdateDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreAreaType: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool IgnoreAreaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnCreation: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: true in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool EnableOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceListener: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool FaceListener
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreVerticalDistance: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool IgnoreVerticalDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// debugType: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "&lt;untyped&gt;" in Morrison.<br/>
		/// </remarks>
		string debugType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
