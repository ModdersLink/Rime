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
	/// RootMotionComponentData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IRootMotionComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'RootMotionComponentBinding' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { EnableNavigationMode: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableFullTransform: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableVelocityControlY: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableVelocityControl: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableVelocityControlXZ: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableVelocityControlUseFacing: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond, { IsYawSnappedPerpendicularToSpline: { AssetRef: null }, DisableComponent: { AssetRef: null }, DisableSplineVerticalSnapping: { AssetRef: null }, RequestTeleport: { AssetRef: null }, EnableVelocityControlUseFacing: { AssetRef: null }, EnableNavigationMode: { AssetRef: null }, EnableFullTransform: { AssetRef: null }, DisableSplineYawSnapping: { AssetRef: null }, EnableVelocityControl: { AssetRef: null } } in Morrison.<br/>
		/// </remarks>
		IRootMotionComponentBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAuthoritativeMaxVel: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 40.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float ClientAuthoritativeMaxVel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 2 in Beyond, Morrison.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLockToNavGraphMode: 'LockToNavGraphMode' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 1 in Beyond, Morrison.<br/>
		/// </remarks>
		LockToNavGraphMode DefaultLockToNavGraphMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSnappingToNavigableSpace: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool EnableSnappingToNavigableSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestHairTeleportRef: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef RequestHairTeleportRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
