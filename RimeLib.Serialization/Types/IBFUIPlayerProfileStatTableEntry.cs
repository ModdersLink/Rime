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
	/// BFUIPlayerProfileStatTableEntry, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlayerProfileStatTableEntry
	{
		/// <remarks>
		/// TableName: 'LocalizedString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedString? TableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderNames: 'LocalizedString[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILocalizedString?> HeaderNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatRows: 'BFUIPlayerProfileStatRowEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlayerProfileStatRowEntry> StatRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
