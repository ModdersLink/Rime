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
	/// CapsuleAoRigAsset, declared in Dingo, Dingo_1.0.32.5, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Morrison.<br/>
	/// </remarks>
	public interface ICapsuleAoRigAsset :
		IAsset
	{
		/// <remarks>
		/// AoOccluders: 'AoOccluderEditorData[]' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		IList<IAoOccluderEditorData> AoOccluders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
