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
	/// SoundPrimeEntityData, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface ISoundPrimeEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SoundPrimeEntityData.DataAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;ISoundDataAsset?&gt;: 'SoundDataAsset[]' from Venice.<br/>
		/// </remarks>
		public union DataAssetsUnion(IList<IDataContainer?>, IList<ISoundDataAsset?>);

		/// <remarks>
		/// DataAssets: 'DataContainer[]' in MOHW, 'SoundDataAsset[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		DataAssetsUnion DataAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
