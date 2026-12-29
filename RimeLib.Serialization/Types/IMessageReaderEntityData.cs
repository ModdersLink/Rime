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
	/// MessageReaderEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IMessageReaderEntityData :
		IEntityData
	{
		/// <remarks>
		/// HasCategoryList: 'CategoryAsset[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ICategoryAsset?> HasCategoryList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCategoryListHashes: 'UInt32[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<uint> HasCategoryListHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
