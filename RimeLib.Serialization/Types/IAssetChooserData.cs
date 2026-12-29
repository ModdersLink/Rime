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
	/// AssetChooserData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAssetChooserData :
		IDataContainer
	{
		/// <remarks>
		/// Assets: 'DataContainer[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDataContainer?> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetIndexChooser: 'AssetIndexChooserData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAssetIndexChooserData? AssetIndexChooser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
