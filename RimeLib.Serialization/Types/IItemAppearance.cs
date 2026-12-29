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
	/// ItemAppearance, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IItemAppearance :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ItemType: 'BaseItemType' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseItemType? ItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parts: 'ItemPartAppearance[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IItemPartAppearance?> Parts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
