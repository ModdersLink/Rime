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
	/// PVZAntAnimatableEntityData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// Default of AntAnimatableEntityData.Realm: 0 in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZAntAnimatableEntityData :
		IAntAnimatableEntityData
	{
		/// <remarks>
		/// PVZAnimationBinding: 'PVZAnimationBinding' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { IsHighLod: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimationCullingIsDisabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WasUnculledThisFrame: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		IPVZAnimationBinding PVZAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressAnimationCullingDistance: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		new float SuppressAnimationCullingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasVisualUpdates: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool HasVisualUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSpawnUp: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		new bool ForceSpawnUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableApplyWorldTransform: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		new bool DisableApplyWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
