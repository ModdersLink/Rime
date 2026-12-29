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
	/// TransformDamperEntityData, declared in Excalibur, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ITransformDamperEntityData :
		IEntityData,
		IMiscEntityBaseData
	{
		/// <remarks>
		/// In: 'LinearTransform' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ILinearTransform In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto, none in NFS12.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationLerpFactor: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float OrientationLerpFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionLerpFactor: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float PositionLerpFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransDamping: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float TransDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotDamping: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float RotDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BankingDamping: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float BankingDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
