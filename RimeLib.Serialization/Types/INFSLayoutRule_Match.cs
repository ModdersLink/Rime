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
	/// NFSLayoutRule_Match, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSLayoutRule_Match :
		INFSLayoutRule
	{
		/// <remarks>
		/// MatchTags: 'NFSItemTags' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Tags: null, TagIds: null, HasBeenBuilt: false } in Excalibur.<br/>
		/// </remarks>
		INFSItemTags MatchTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFoundScore: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1 in Excalibur.<br/>
		/// </remarks>
		int MatchFoundScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchMissingScore: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1 in Excalibur.<br/>
		/// </remarks>
		int MatchMissingScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
