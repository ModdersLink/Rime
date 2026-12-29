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
	/// DingoRegionCullingPolicyAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoRegionCullingPolicyAsset :
		IAsset
	{
		/// <summary>
		/// The type of DingoRegionCullingPolicyAsset.RegionPolicyInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x5d5c6339&gt;: '_type_0x5d5c6339[]' from Dingo.<br/>
		/// IList&lt;I_type_0xc92a0f0d&gt;: '_type_0xc92a0f0d[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RegionPolicyInputsUnion(IList<I_type_0x5d5c6339>, IList<I_type_0xc92a0f0d>);

		/// <remarks>
		/// DesignerEnum: 'DesignerEnumeration' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDesignerEnumeration? DesignerEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionPolicyInputs: '_type_0x5d5c6339[]' in Dingo, '_type_0xc92a0f0d[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		RegionPolicyInputsUnion RegionPolicyInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x207a1a13: '_type_0xef169fe5[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0xef169fe5> _field_0x207a1a13
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x11318598: '_type_0x4cf800ed[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x4cf800ed> _field_0x11318598
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
