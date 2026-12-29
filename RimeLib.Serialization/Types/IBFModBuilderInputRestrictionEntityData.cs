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
	/// BFModBuilderInputRestrictionEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFModBuilderInputRestrictionEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of BFModBuilderInputRestrictionEntityData.EnumAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBFModBuilderInputEnumValueList?: 'BFModBuilderInputEnumValueList' from Glacier.<br/>
		/// IBFModBuilderInputEnumAsset?: 'BFModBuilderInputEnumAsset' from Kingston.<br/>
		/// </remarks>
		public union EnumAssetUnion(IBFModBuilderInputEnumValueList?, IBFModBuilderInputEnumAsset?);

		/// <remarks>
		/// EnumAsset: 'BFModBuilderInputEnumValueList' in Glacier, 'BFModBuilderInputEnumAsset' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		EnumAssetUnion EnumAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
