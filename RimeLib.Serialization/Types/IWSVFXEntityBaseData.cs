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
	/// WSVFXEntityBaseData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IWSVFXEntityBaseData :
		IEntityData
	{
		/// <remarks>
		/// MaxInstances: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		int MaxInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawTransformEffectLocation: 'LinearTransform' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom.<br/>
		/// </remarks>
		ILinearTransform RawTransformEffectLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attach: 'EntityAttachData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IEntityAttachData? Attach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'EffectParameter[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IEffectParameter?> EffectParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttached: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool StayAttached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOwnerCullId: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool UseOwnerCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeOwnerCullId: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ExcludeOwnerCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutOnDestroyed: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool FadeOutOnDestroyed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
