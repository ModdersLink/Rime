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
	/// VoclTriggerAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IVoclTriggerAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of VoclTriggerAsset.ParameterMappings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x7028a01b?&gt;: '_type_0x7028a01b[]' from Dingo.<br/>
		/// IList&lt;I_type_0xcdcfe052?&gt;: '_type_0xcdcfe052[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ParameterMappingsUnion(IList<I_type_0x7028a01b?>, IList<I_type_0xcdcfe052?>);

		/// <remarks>
		/// Hierarchy: 'VoclLogicData[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVoclLogicData?> Hierarchy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterMappings: '_type_0x7028a01b[]' in Dingo, '_type_0xcdcfe052[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ParameterMappingsUnion ParameterMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'VoclDynamicValue[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVoclDynamicValue?> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x28afebad: 'VoclSourcePool[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVoclSourcePool?> _field_0x28afebad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CachedValues: 'VoclCachedValue[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVoclCachedValue?> CachedValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3397f933: 'VoclLogicCondition[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVoclLogicCondition?> _field_0x3397f933
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x415c5406: 'CString[]' in Dingo.<br/>
		/// Flags: Homogeneous in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0x415c5406
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveUpdatePeriod: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float PassiveUpdatePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingId: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint TrackingId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterUpdateMode: 'VoclParameterUpdateMode' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		VoclParameterUpdateMode ParameterUpdateMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDisabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool IsDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPassive: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool IsPassive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDevelopmentOnly: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool IsDevelopmentOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9eeaec5f: 'VoclSourcePool[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVoclSourcePool?> _field_0x9eeaec5f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcbcbc7bb: 'VoclLogicCondition[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVoclLogicCondition?> _field_0xcbcbc7bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfd51160f: 'CString[]' in Dingo_1.0.32.5.<br/>
		/// Flags: Homogeneous in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<string> _field_0xfd51160f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
