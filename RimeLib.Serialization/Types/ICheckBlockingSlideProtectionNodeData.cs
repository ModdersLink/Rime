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
	/// CheckBlockingSlideProtectionNodeData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ICheckBlockingSlideProtectionNodeData :
		IFootballAttributeNodeData
	{
		/// <remarks>
		/// ActiveSlideProtection: 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData ActiveSlideProtection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlideProtections: 'BTSlideProtection[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<BTSlideProtection> SlideProtections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
