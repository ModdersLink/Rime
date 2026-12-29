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
	/// PA2BehaviorEntityData, declared in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IPA2BehaviorEntityData :
		IEntityData
	{
		/// <remarks>
		/// OverridePrimaryTargetPosition: 'Vec3' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Contact, FC25, FC26, Incom, Morrison, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 OverridePrimaryTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingBone: 'GameplayBones' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: -79142133 in Beyond, FC25, FC26, Glacier, Morrison, Talladega, 3 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		GameplayBones TargetingBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTargetingMode: 'PA2TargetingMode' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		PA2TargetingMode PrimaryTargetingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlanceTargetingMode: 'PA2TargetingMode' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		PA2TargetingMode GlanceTargetingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDefaultEnabled: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: true in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool IsDefaultEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToTarget: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool SnapToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePrimaryTargetEnabled: 'Boolean' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		bool OverridePrimaryTargetEnabled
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
