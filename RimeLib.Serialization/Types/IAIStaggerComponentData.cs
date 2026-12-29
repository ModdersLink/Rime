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
	/// AIStaggerComponentData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAIStaggerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'AIStaggerComponentBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { TriggerStagger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StaggerType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StaggerCanMove: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StaggerYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StaggerYawWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAIStaggerComponentBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaggerAnimations: 'AIStaggerAnimationAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIStaggerAnimationAsset? StaggerAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerStaggerDecayRate: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 15.0 in Casablanca.<br/>
		/// </remarks>
		float TriggerStaggerDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaggerTypeDecayRate: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 100.0 in Casablanca.<br/>
		/// </remarks>
		float StaggerTypeDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerStaggerThreshold: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 40.0 in Casablanca.<br/>
		/// </remarks>
		float TriggerStaggerThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeavyStaggerThreshold: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 30.0 in Casablanca.<br/>
		/// </remarks>
		float HeavyStaggerThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightStaggerCooldownDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float LightStaggerCooldownDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeavyStaggerCooldownDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2.0 in Casablanca.<br/>
		/// </remarks>
		float HeavyStaggerCooldownDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
