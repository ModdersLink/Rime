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
	/// NFSUIAudioCompData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface INFSUIAudioCompData :
		IUIComponentData
	{
		/// <remarks>
		/// AudioMap: 'NFSUIAudioData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INFSUIAudioData> AudioMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIGraph: 'UIGraphAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IUIGraphAsset? UIGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
