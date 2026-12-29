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
	/// TransformLookAtEntityData, declared in Beyond, Contact, DAI, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ITransformLookAtEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputTransform: 'LinearTransform' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		ILinearTransform InputTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpAxis: 'Vec3' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		IVec3 UpAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'Vec3' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		IVec3 Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: 2 in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoUpdateOutput: 'Boolean' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		bool AutoUpdateOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
