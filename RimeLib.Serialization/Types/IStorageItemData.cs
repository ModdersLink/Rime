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
	/// StorageItemData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IStorageItemData :
		IBeyondGstItemData
	{
		/// <remarks>
		/// DefaultContents: 'ItemAmount[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IItemAmount> DefaultContents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StorageSpaceLimitFormula: 'IntStatFormula' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IIntStatFormula? StorageSpaceLimitFormula
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
