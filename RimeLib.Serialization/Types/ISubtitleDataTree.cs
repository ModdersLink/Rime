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
	/// SubtitleDataTree, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface ISubtitleDataTree :
		ITreeBase
	{
		/// <remarks>
		/// Subtitles: 'SubtitleMainDataNode[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<ISubtitleMainDataNode?> Subtitles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
