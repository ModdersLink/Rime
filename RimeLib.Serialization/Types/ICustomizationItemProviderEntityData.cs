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
	/// CustomizationItemProviderEntityData, declared in Excalibur, Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis.<br/>
	/// </remarks>
	public interface ICustomizationItemProviderEntityData :
		IEntityData,
		IMenuPanelItemProviderEntityData
	{
		/// <remarks>
		/// ValueType: 'TypeInfoRef' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Excalibur.<br/>
		/// </remarks>
		ITypeInfoRef ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceCatalog: 'ItemCatalogItemData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemCatalogItemData? SourceCatalog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Balance: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint Balance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
