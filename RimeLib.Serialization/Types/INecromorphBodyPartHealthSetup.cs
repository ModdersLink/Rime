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
	/// NecromorphBodyPartHealthSetup, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface INecromorphBodyPartHealthSetup :
		IProjectileCollisionEntityHealthSetupBase
	{
		/// <remarks>
		/// PreCutSocket: 'SocketId' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ISocketId PreCutSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutSocket: 'SocketId' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ISocketId CutSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DanglingTimeline: 'BWStatusEffect' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWStatusEffect? DanglingTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmorShapeHealthStat: 'FloatStatFormula' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatStatFormula? ArmorShapeHealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoreShapeHealthStat: 'FloatStatFormula' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatStatFormula? CoreShapeHealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionHealthFusionParameter: 'FusionSlotParameter' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFusionSlotParameter? SectionHealthFusionParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearanceCullTag: 'AppearanceCullTag' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IAppearanceCullTag? AppearanceCullTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanDanglePercentage: 'FloatStatFormula' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatStatFormula? CanDanglePercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DismembermentTimeline: 'BWStatusEffect' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWStatusEffect? DismembermentTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'NecromorphBodyPartHealthSetupBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { HideLimbChain: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ForceDismembermentReadOnly: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Dismemberable: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ArmorShapeIntegrity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CoreShapeIntegrity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatedDismembermentReadOnly: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		INecromorphBodyPartHealthSetupBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableOnDismemberment: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ForceDisableOnDismemberment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDismemberableDamage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool OverrideDismemberableDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dismemberable: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool Dismemberable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanDangle: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool CanDangle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountTowardDismembermentTotal: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool CountTowardDismembermentTotal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
