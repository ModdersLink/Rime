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
	/// OpticksGameHighlightData, declared in FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksGameHighlightData :
		IDataContainer
	{
		/// <remarks>
		/// Tags: 'CString[]' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// </remarks>
		IList<string> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIData: 'OpticksGameHighlightUIData' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// </remarks>
		IOpticksGameHighlightUIData? UIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTime: 'Float64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		double StartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndTime: 'Float64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		double EndTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Guid' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC26.<br/>
		/// </remarks>
		Guid Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'Int32' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
