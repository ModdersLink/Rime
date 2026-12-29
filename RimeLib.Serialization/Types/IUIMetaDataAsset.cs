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
	/// UIMetaDataAsset, declared in Incom, PVZGW3, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IUIMetaDataAsset :
		IAsset
	{
		/// <summary>
		/// The type of UIMetaDataAsset.Items, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIItemMetaDataBase?&gt;: 'UIItemMetaDataBase[]' from Incom, Walrus, Whiteshark.<br/>
		/// IList&lt;IUIItemDescription?&gt;: 'UIItemDescription[]' from PVZGW3.<br/>
		/// </remarks>
		public union ItemsUnion(IList<IUIItemMetaDataBase?>, IList<IUIItemDescription?>);

		/// <remarks>
		/// Items: 'UIItemMetaDataBase[]' in Incom, Walrus, Whiteshark, 'UIItemDescription[]' in PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// </remarks>
		ItemsUnion Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Assets: 'UIMetaDataAsset[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IUIMetaDataAsset?> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Currencies: 'UICurrencyMetaData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IUICurrencyMetaData?> Currencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HashedTextures: 'UITextureHashRef[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IUITextureHashRef?> HashedTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
