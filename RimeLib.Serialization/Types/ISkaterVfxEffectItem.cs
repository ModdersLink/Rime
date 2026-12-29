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
	/// SkaterVfxEffectItem, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkaterVfxEffectItem :
		IDataContainer
	{
		/// <summary>
		/// The type of SkaterVfxEffectItem.Effects, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x60276793?&gt;: '_type_0x60276793[]' from Dingo.<br/>
		/// IList&lt;I_type_0x2a6b732b?&gt;: '_type_0x2a6b732b[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union EffectsUnion(IList<I_type_0x60276793?>, IList<I_type_0x2a6b732b?>);

		/// <remarks>
		/// _field_0xcd1ad17a: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xcd1ad17a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc0798782: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xc0798782
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x67737a55: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x67737a55
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionFunction: 'ExpressionFunctionTypeInfoAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IExpressionFunctionTypeInfoAsset? ExpressionFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4d3d7cdf: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x4d3d7cdf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x359698e2: 'UInt64' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		ulong _field_0x359698e2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xca47209b: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0xca47209b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6f68791a: 'AntRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetRef: null } in Dingo.<br/>
		/// </remarks>
		IAntRef _field_0x6f68791a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effects: '_type_0x60276793[]' in Dingo, '_type_0x2a6b732b[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		EffectsUnion Effects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LifetimeEffectParameter: 'EffectParameter' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEffectParameter? LifetimeEffectParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x74e35dc6: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x74e35dc6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolDownTime: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float CoolDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb3840d21: 'SkaterVfxEffectItemTriggerUsage' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		SkaterVfxEffectItemTriggerUsage _field_0xb3840d21
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfc352ec7: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xfc352ec7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0eb86d63: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x0eb86d63
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerType: 'SkaterVfxEffectItemTrigger' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SkaterVfxEffectItemTrigger TriggerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownType: 'SkaterVfxEffectItemCooldownType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SkaterVfxEffectItemCooldownType CooldownType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x87487f9d: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x87487f9d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9970e64b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x9970e64b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillEffectsGameState: 'AntRef' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef KillEffectsGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xef4f7ade: 'AntRef' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef _field_0xef4f7ade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf3ff903d: 'UInt64' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ulong _field_0xf3ff903d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa8f9167e: 'AntRef' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef _field_0xa8f9167e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerEffectsGameState: 'AntRef' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef TriggerEffectsGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownGameState: 'AntRef' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef CooldownGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc15c5d4: 'AntRef' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef _field_0xdc15c5d4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x43ca63ef: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x43ca63ef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcad3a15f: 'SkaterVfxEffectItemTriggerUsage' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		SkaterVfxEffectItemTriggerUsage _field_0xcad3a15f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6c386f38: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x6c386f38
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xee6145b4: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0xee6145b4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb5373e57: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xb5373e57
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0332a833: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x0332a833
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
