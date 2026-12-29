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
	/// DiceAttachmentJointsParameter, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceAttachmentJointsParameter :
		IMeshComputeParameter
	{
		/// <remarks>
		/// AttachementEntryPerLod: 'DiceAttachmentJointsDataEntry' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Lod0: null, Lod5: null, Lod4: null, Lod3: null, Lod1: null, Lod2: null } in Glacier.<br/>
		/// </remarks>
		IDiceAttachmentJointsDataEntry AttachementEntryPerLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
