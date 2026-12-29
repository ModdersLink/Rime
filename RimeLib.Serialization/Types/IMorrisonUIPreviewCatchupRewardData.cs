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
	/// MorrisonUIPreviewCatchupRewardData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMorrisonUIPreviewCatchupRewardData :
		IPreviewSelectionData
	{
		/// <remarks>
		/// Rows: 'MorrisonCatchupRewardPreviewRow[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IMorrisonCatchupRewardPreviewRow> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
