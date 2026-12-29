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
	/// BFUILoadingScreenLabelElementData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUILoadingScreenLabelElementData :
		IRimeLabelElementData
	{
		/// <remarks>
		/// DisplayContexts: 'BFUILoadingScreenDisplayContext[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<BFUILoadingScreenDisplayContext> DisplayContexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelType: 'BFUILoadingScreenLabelType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUILoadingScreenLabelType LabelType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
