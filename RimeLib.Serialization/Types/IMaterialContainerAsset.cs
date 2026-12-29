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
	/// MaterialContainerAsset, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IMaterialContainerAsset :
		IAsset
	{
		/// <summary>
		/// The type of MaterialContainerAsset.MaterialPairs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IMaterialContainerPair?&gt;: 'MaterialContainerPair[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union MaterialPairsUnion(IList<IDataContainer?>, IList<IMaterialContainerPair?>);

		/// <remarks>
		/// MaterialPairs: 'DataContainer[]' in MOHW, 'MaterialContainerPair[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MaterialPairsUnion MaterialPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialNames: 'CString[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<string> MaterialNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
