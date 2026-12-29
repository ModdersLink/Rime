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
	/// OpticksGameHighlightDataList, declared in FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksGameHighlightDataList :
		IDataContainer
	{
		/// <remarks>
		/// Array: 'OpticksGameHighlightData[]' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// </remarks>
		IList<IOpticksGameHighlightData?> Array
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
