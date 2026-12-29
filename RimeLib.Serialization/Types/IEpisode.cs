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
	/// Episode, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IEpisode
	{
		/// <remarks>
		/// Name: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "" in Tunguska.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Chapters: 'Chapter[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IChapter?> Chapters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCompleted: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool IsCompleted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
