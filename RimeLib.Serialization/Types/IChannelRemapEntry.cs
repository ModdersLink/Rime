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
	/// ChannelRemapEntry, declared in FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IChannelRemapEntry
	{
		/// <remarks>
		/// InputName: 'CString' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string InputName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputNames: 'CString[]' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<string> OutputNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
