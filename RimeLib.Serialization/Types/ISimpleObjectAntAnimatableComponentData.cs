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
	/// SimpleObjectAntAnimatableComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface ISimpleObjectAntAnimatableComponentData :
		ILodAntAnimatableComponentData
	{
		/// <remarks>
		/// SimpleObjectLodEnables: 'LodEnableBinding[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<ILodEnableBinding> SimpleObjectLodEnables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleObjectTypeEnum: 'AntEnumeration' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IAntEnumeration? SimpleObjectTypeEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleObjectBinding: 'SimpleObjectBinding' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { SimpleObjectType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1.<br/>
		/// </remarks>
		ISimpleObjectBinding SimpleObjectBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
