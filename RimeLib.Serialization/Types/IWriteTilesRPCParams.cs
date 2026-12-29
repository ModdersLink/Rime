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
	/// WriteTilesRPCParams, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IWriteTilesRPCParams :
		IDataContainer
	{
		/// <remarks>
		/// Result: 'BakeResult' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { TileSizes: null, InputChecksums: null, Layers: null, Buffer: null, Success: false } in Dingo, { Buffer: null, InputChecksums: null, Layers: null, TileSizes: null, Success: false } in Dingo_1.0.32.5, { Buffer: null, Layers: null, TileSizes: null, InputChecksums: null, Success: false } in Glacier.<br/>
		/// </remarks>
		IBakeResult Result
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrakeWorldComponentPath: 'CString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string DrakeWorldComponentPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
