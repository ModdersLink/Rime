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
	/// CapsuleAoComponentData, declared in Dingo, Dingo_1.0.32.5, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Morrison.<br/>
	/// </remarks>
	public interface ICapsuleAoComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// ReferenceRig: 'CapsuleAoRigAsset' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		ICapsuleAoRigAsset? ReferenceRig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AoOccluders: 'AoOccluderEditorData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAoOccluderEditorData> AoOccluders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
