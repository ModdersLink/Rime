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
	/// CryoTextureResourceMap, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICryoTextureResourceMap :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of CryoTextureResourceMap.TextureResourceMapItems, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICryoTextureResourceMapItem&gt;: 'CryoTextureResourceMapItem[]' from FC25, FC26, Madden26.<br/>
		/// IList&lt;ICryoTextureResouceMapItem&gt;: 'CryoTextureResouceMapItem[]' from Madden25.<br/>
		/// </remarks>
		public union TextureResourceMapItemsUnion(IList<ICryoTextureResourceMapItem>, IList<ICryoTextureResouceMapItem>);

		/// <remarks>
		/// TextureResourceMapItems: 'CryoTextureResourceMapItem[]' in FC25, FC26, Madden26, 'CryoTextureResouceMapItem[]' in Madden25.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		TextureResourceMapItemsUnion TextureResourceMapItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
